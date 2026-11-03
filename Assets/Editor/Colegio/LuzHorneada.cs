using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

namespace EstanDentro.EditorColegio
{
    /// <summary>
    /// Luz horneada del colegio con Adaptive Probe Volumes (Henry 03-nov: «exprimir Unity, acercarse a RE Requiem»).
    /// La luz rebota en paredes, piso y techo (antes era falsa: una luz puntual "Rebote" bajo cada tubo).
    /// Dos escenarios horneados que se mezclan en el juego (Scripts/Colegio/LuzEscenarios.cs):
    ///   Luz    → tubos, bombillos y luna encendidos (antes del apagón).
    ///   Apagon → solo la luna entra por las ventanas.
    /// Línea de comandos: -executeMethod EstanDentro.EditorColegio.LuzHorneada.Batch
    /// </summary>
    public static class LuzHorneada
    {
        const string ESCENA = "Assets/Scenes/Colegio/Colegio.unity";
        const string SET = "Assets/Scenes/Colegio/Colegio_Sondas.asset";
        const string AJUSTES_LUZ = "Assets/Scenes/Colegio/Colegio_Iluminacion.lighting";
        public const string LUZ = "Luz", APAGON = "Apagon";

        public static void Batch()
        {
            try
            {
                Preparar();
                bool ok = Hornear();
                EditorApplication.Exit(ok ? 0 : 1);
            }
            catch (System.Exception e) { Debug.LogError("[Luz] " + e); EditorApplication.Exit(1); }
        }

        [MenuItem("Están Dentro/Luz horneada (preparar y hornear)")]
        public static void Menu() { Preparar(); Hornear(); }

        public static void Preparar()
        {
            AsegurarSondasEnCalidades();
            var escena = EditorSceneManager.OpenScene(ESCENA, OpenSceneMode.Single);

            int rebotes = 0, renderers = 0;
            foreach (var l in Object.FindObjectsByType<Light>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (l.gameObject.name == "Rebote") { Object.DestroyImmediate(l.gameObject); rebotes++; continue; }  // el rebote ahora es de verdad
                if (l.GetComponentInParent<Interaction.Flashlight>()) continue;
                l.lightmapBakeType = LightmapBakeType.Mixed;                // directa en tiempo real + rebote horneado
            }
            foreach (var r in Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (!GameObjectUtility.GetStaticEditorFlags(r.gameObject).HasFlag(StaticEditorFlags.ContributeGI)) continue;
                r.receiveGI = ReceiveGI.LightProbes;                         // sin lightmaps: todo de las sondas (rápido y liviano)
                renderers++;
            }

            var pv = Object.FindAnyObjectByType<ProbeVolume>();
            if (!pv) pv = new GameObject("Sondas_Colegio").AddComponent<ProbeVolume>();
            pv.mode = ProbeVolume.Mode.Global;
            pv.fillEmptySpaces = false;

            if (!Object.FindAnyObjectByType<Colegio.LuzEscenarios>())
                new GameObject("Luz_Escenarios").AddComponent<Colegio.LuzEscenarios>();

            var ajustes = AssetDatabase.LoadAssetAtPath<LightingSettings>(AJUSTES_LUZ);
            if (!ajustes) { ajustes = new LightingSettings(); AssetDatabase.CreateAsset(ajustes, AJUSTES_LUZ); }
            ajustes.bakedGI = true;
            ajustes.realtimeGI = false;
            ajustes.lightmapper = LightingSettings.Lightmapper.ProgressiveGPU;
            ajustes.mixedBakeMode = MixedLightingMode.IndirectOnly;
            ajustes.autoGenerate = false;
            Lightmapping.lightingSettings = ajustes;

            var set = AssetDatabase.LoadAssetAtPath<ProbeVolumeBakingSet>(SET);
            if (!set) { set = ScriptableObject.CreateInstance<ProbeVolumeBakingSet>(); AssetDatabase.CreateAsset(set, SET); }
            set.minDistanceBetweenProbes = 1f;      // una sonda por metro cerca de paredes y muebles
            set.simplificationLevels = 3;           // 1, 3, 9 y 27 m en el aire libre
            set.skyOcclusion = true;                // las ventanas dejan entrar el cielo, los pasillos interiores no
            set.TryAddScenario(LUZ);
            set.TryAddScenario(APAGON);
            set.TryAddScene(AssetDatabase.AssetPathToGUID(ESCENA));
            EditorUtility.SetDirty(set);

            EditorSceneManager.MarkSceneDirty(escena);
            EditorSceneManager.SaveScene(escena);
            AssetDatabase.SaveAssets();
            Debug.Log($"[Luz] preparado: {rebotes} rebotes falsos quitados, {renderers} superficies reciben luz de las sondas");
        }

        /// <summary>Hornea los dos escenarios. Devuelve false si Unity no pudo hornear (p. ej. HDRP sin iniciar).</summary>
        public static bool Hornear()
        {
            IniciarHDRP();
            var set = AssetDatabase.LoadAssetAtPath<ProbeVolumeBakingSet>(SET);
            var luces = Object.FindObjectsByType<Light>(FindObjectsSortMode.None)
                .Where(l => !l.GetComponentInParent<Interaction.Flashlight>()).ToArray();

            bool ok = true;
            foreach (var escenario in new[] { LUZ, APAGON })
            {
                ActivarEscenario(set, escenario);
                foreach (var l in luces) l.enabled = escenario == LUZ || l.type == LightType.Directional;   // apagón: solo la luna
                var t = Time.realtimeSinceStartup;
                bool hecho = Lightmapping.Bake();
                Debug.Log($"[Luz] escenario {escenario}: {(hecho ? "horneado" : "FALLÓ")} en {Time.realtimeSinceStartup - t:F0} s");
                ok &= hecho;
            }
            foreach (var l in luces) l.enabled = true;
            ActivarEscenario(set, LUZ);

            var escena = EditorSceneManager.GetActiveScene();
            EditorSceneManager.MarkSceneDirty(escena);
            EditorSceneManager.SaveScene(escena);
            AssetDatabase.SaveAssets();
            Debug.Log($"[Luz] escenarios horneados: {string.Join(", ", set.lightingScenarios)} (ok={ok})");
            return ok;
        }

        static void ActivarEscenario(ProbeVolumeBakingSet set, string nombre)
        {
            // SetActiveScenario es internal en Core RP 17: se llama por reflexión (el nombre público solo existe en tiempo de juego)
            var m = typeof(ProbeVolumeBakingSet).GetMethod("SetActiveScenario", BindingFlags.Instance | BindingFlags.NonPublic);
            m?.Invoke(set, new object[] { nombre, false });
        }

        /// <summary>En modo batch nadie dibuja la escena y HDRP no arranca: un render de una cámara lo inicia.</summary>
        static void IniciarHDRP()
        {
            var go = new GameObject("_iniciarHDRP");
            var cam = go.AddComponent<Camera>();
            cam.targetTexture = new RenderTexture(64, 64, 24);
            cam.Render();
            Object.DestroyImmediate(cam.targetTexture);
            Object.DestroyImmediate(go);
            Debug.Log($"[Luz] HDRP listo={ProbeReferenceVolume.instance.isInitialized}");
        }

        /// <summary>Las tres calidades (Alta, Media, Baja) usan sondas y escenarios: en tiempo de juego cuestan muy poco.</summary>
        static void AsegurarSondasEnCalidades()
        {
            foreach (var guid in AssetDatabase.FindAssets("t:HDRenderPipelineAsset", new[] { "Assets/Settings" }))
            {
                var asset = AssetDatabase.LoadAssetAtPath<HDRenderPipelineAsset>(AssetDatabase.GUIDToAssetPath(guid));
                var so = new SerializedObject(asset);
                so.FindProperty("m_RenderPipelineSettings.lightProbeSystem").intValue = (int)RenderPipelineSettings.LightProbeSystem.AdaptiveProbeVolumes;
                so.FindProperty("m_RenderPipelineSettings.supportProbeVolumeScenarios").boolValue = true;
                so.FindProperty("m_RenderPipelineSettings.supportProbeVolumeScenarioBlending").boolValue = true;
                so.ApplyModifiedPropertiesWithoutUndo();
                Debug.Log($"[Luz] {asset.name}: sondas + escenarios activados");
            }
        }
    }
}
