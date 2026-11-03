using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

namespace EstanDentro.EditorMejoras
{
    /// <summary>
    /// El final pasa en un hospital DE VERDAD, no dentro del aula (Henry 03-nov: «no tiene lógica que el hospital esté en
    /// un salón»). Se toma el cuarto que arma MejorasEscena.CuartoHospital (cama, Pa, monitor, flores…) y se lleva lejos del
    /// colegio, adentro de su propio cuarto: paredes claras, piso de vinilo, ventana con luz de día, panel de techo blanco
    /// y un volumen de imagen propio (sin niebla, sin el filtro oscuro del colegio). El contraste dice «esto es real».
    /// Línea de comandos: -executeMethod EstanDentro.EditorMejoras.HospitalReal.Batch
    /// </summary>
    public static class HospitalReal
    {
        const string ESCENA = "Assets/Scenes/Colegio/Colegio.unity";
        const string MAT = "Assets/Art/Hospital/Materiales_Cuarto";
        static readonly Vector3 LEJOS = new Vector3(0f, 0f, -420f);      // fuera del colegio y de la niebla del barrio
        const float ANCHO = 6.0f, LARGO = 9.3f, ALTO = 2.9f;               // un cuarto de hospital normal

        public static void Batch()
        {
            try
            {
                var escena = EditorSceneManager.OpenScene(ESCENA, OpenSceneMode.Single);
                Mover();
                LimpiezaFinalViejo.Aplicar();
                EditorSceneManager.MarkSceneDirty(escena);
                EditorSceneManager.SaveScene(escena);
                EditorApplication.Exit(0);
            }
            catch (System.Exception e) { Debug.LogError("[Hospital] " + e); EditorApplication.Exit(1); }
        }

        /// <summary>Lleva el cuarto lejos y le construye las paredes, la luz y la imagen de un hospital real.</summary>
        public static void Mover()
        {
            var raiz = EditorSceneManager.GetActiveScene().GetRootGameObjects().FirstOrDefault(g => g.name == "Mejoras_CuartoHospital");
            if (!raiz) { Debug.LogWarning("[Hospital] no está Mejoras_CuartoHospital"); return; }
            var viejo = raiz.transform.Find("Cuarto_Real"); if (viejo) Object.DestroyImmediate(viejo.gameObject);
            if (raiz.transform.position.z > -100f) raiz.transform.position += LEJOS;   // una sola vez

            // quitar la luz de noche del aula: aquí la luz es de día
            foreach (var n in new[] { "Luz_Relleno" }) { var t = raiz.transform.Find(n); if (t) Object.DestroyImmediate(t.gameObject); }

            var cuarto = new GameObject("Cuarto_Real").transform; cuarto.SetParent(raiz.transform, false);
            Vector3 c = raiz.transform.position;                               // centro del piso
            var pared = Mat("hosp_pared", new Color(0.86f, 0.89f, 0.86f), 0.25f);
            var zocalo = Mat("hosp_zocalo", new Color(0.55f, 0.72f, 0.68f), 0.35f);
            var piso = Mat("hosp_piso", new Color(0.72f, 0.73f, 0.72f), 0.55f);
            var techo = Mat("hosp_techo", new Color(0.95f, 0.95f, 0.94f), 0.1f);
            var cielo = Mat("hosp_ventana", Color.white, 0f, new Color(0.85f, 0.92f, 1f) * 6f);

            float x0 = c.x - ANCHO / 2f, x1 = c.x + ANCHO / 2f, z0 = c.z - LARGO / 2f, z1 = c.z + LARGO / 2f, y = c.y;
            Caja(cuarto, "Piso", new Vector3(c.x, y - 0.05f, c.z), new Vector3(ANCHO + 0.4f, 0.1f, LARGO + 0.4f), piso);
            Caja(cuarto, "Techo", new Vector3(c.x, y + ALTO + 0.05f, c.z), new Vector3(ANCHO + 0.4f, 0.1f, LARGO + 0.4f), techo);
            Caja(cuarto, "Pared_Sur", new Vector3(c.x, y + ALTO / 2f, z0 - 0.05f), new Vector3(ANCHO, ALTO, 0.1f), pared);
            Caja(cuarto, "Pared_Este", new Vector3(x1 + 0.05f, y + ALTO / 2f, c.z), new Vector3(0.1f, ALTO, LARGO), pared);
            Caja(cuarto, "Pared_Oeste", new Vector3(x0 - 0.05f, y + ALTO / 2f, c.z), new Vector3(0.1f, ALTO, LARGO), pared);
            // pared norte con la ventana grande (1,2 m del piso, 2,4 × 1,3 m)
            float vx = c.x + 1.2f, vw = 2.4f, vy0 = y + 1.0f, vh = 1.3f;
            Caja(cuarto, "Pared_Norte_Izq", new Vector3((x0 + vx - vw / 2f) / 2f, y + ALTO / 2f, z1 + 0.05f), new Vector3(vx - vw / 2f - x0, ALTO, 0.1f), pared);
            Caja(cuarto, "Pared_Norte_Der", new Vector3((x1 + vx + vw / 2f) / 2f, y + ALTO / 2f, z1 + 0.05f), new Vector3(x1 - (vx + vw / 2f), ALTO, 0.1f), pared);
            Caja(cuarto, "Pared_Norte_Bajo", new Vector3(vx, y + (vy0 - y) / 2f, z1 + 0.05f), new Vector3(vw, vy0 - y, 0.1f), pared);
            Caja(cuarto, "Pared_Norte_Alto", new Vector3(vx, (vy0 + vh + y + ALTO) / 2f, z1 + 0.05f), new Vector3(vw, y + ALTO - vy0 - vh, 0.1f), pared);
            Caja(cuarto, "Cielo_Ventana", new Vector3(vx, vy0 + vh / 2f, z1 + 1.5f), new Vector3(vw + 2f, vh + 1.5f, 0.05f), cielo);
            foreach (var (n, z) in new[] { ("Zocalo_Sur", z0 + 0.01f), ("Zocalo_Norte", z1 - 0.01f) })
                Caja(cuarto, n, new Vector3(c.x, y + 0.06f, z), new Vector3(ANCHO, 0.12f, 0.02f), zocalo);

            // luz de día por la ventana y el panel del techo
            AreaLuz(cuarto, "Luz_Ventana", new Vector3(vx, vy0 + vh / 2f, z1 - 0.15f), Quaternion.LookRotation(Vector3.back), new Vector2(vw, vh), new Color(1f, 0.97f, 0.92f), 9000f, true);
            AreaLuz(cuarto, "Luz_Techo", new Vector3(c.x - 0.6f, y + ALTO - 0.02f, c.z), Quaternion.LookRotation(Vector3.down, Vector3.forward), new Vector2(1.2f, 0.6f), new Color(0.97f, 0.98f, 1f), 5200f, true);
            AreaLuz(cuarto, "Luz_Relleno_Dia", new Vector3(c.x + 2f, y + ALTO - 0.3f, z0 + 1f), Quaternion.LookRotation(Vector3.down + Vector3.forward), new Vector2(1f, 1f), new Color(0.9f, 0.93f, 1f), 1800f, false);

            ImagenDeDia(cuarto, c);
            Debug.Log($"[Hospital] cuarto real armado en {c} ({ANCHO}×{LARGO} m) con luz de día");
        }

        /// <summary>Volumen local: sin niebla ni filtro rojizo, exposición de día, imagen limpia.</summary>
        static void ImagenDeDia(Transform padre, Vector3 c)
        {
            string ruta = MAT + "/Hospital_Dia_Volumen.asset";
            var perfil = AssetDatabase.LoadAssetAtPath<VolumeProfile>(ruta);
            if (!perfil) { perfil = ScriptableObject.CreateInstance<VolumeProfile>(); AssetDatabase.CreateAsset(perfil, ruta); }
            T Comp<T>() where T : VolumeComponent => perfil.Has<T>() ? perfil.components.OfType<T>().First() : perfil.Add<T>(true);
            var exp = Comp<Exposure>(); exp.mode.Override(ExposureMode.AutomaticHistogram); exp.limitMin.Override(4f); exp.limitMax.Override(10f);
            exp.adaptationSpeedDarkToLight.Override(1.5f);
            var fog = Comp<Fog>(); fog.enabled.Override(false);
            var ca = Comp<ColorAdjustments>(); ca.contrast.Override(4f); ca.saturation.Override(-5f); ca.colorFilter.Override(Color.white); ca.postExposure.Override(0f);
            var smh = Comp<ShadowsMidtonesHighlights>(); smh.shadows.Override(new Vector4(1f, 1f, 1f, 0f)); smh.midtones.Override(new Vector4(1f, 1f, 1f, 0f));
            var vi = Comp<Vignette>(); vi.intensity.Override(0.12f); vi.color.Override(Color.black);
            var gr = Comp<FilmGrain>(); gr.intensity.Override(0f);
            var bl = Comp<Bloom>(); bl.intensity.Override(0.25f);
            var tm = Comp<Tonemapping>(); tm.mode.Override(TonemappingMode.ACES);
            var dof = Comp<DepthOfField>(); dof.focusMode.Override(DepthOfFieldMode.Off);
            foreach (var comp in perfil.components)
                if (comp && !AssetDatabase.Contains(comp)) { comp.name = comp.GetType().Name; comp.hideFlags = HideFlags.HideInInspector | HideFlags.HideInHierarchy; AssetDatabase.AddObjectToAsset(comp, perfil); }
            EditorUtility.SetDirty(perfil);

            var go = new GameObject("Volumen_Hospital"); go.transform.SetParent(padre, false); go.transform.position = c + Vector3.up * ALTO / 2f;
            var col = go.AddComponent<BoxCollider>(); col.isTrigger = true; col.size = new Vector3(ANCHO + 1f, ALTO + 1f, LARGO + 1f);
            var vol = go.AddComponent<Volume>(); vol.isGlobal = false; vol.priority = 500f; vol.blendDistance = 0.5f; vol.sharedProfile = perfil;
        }

        static void Caja(Transform padre, string nombre, Vector3 pos, Vector3 tam, Material m)
        {
            var g = GameObject.CreatePrimitive(PrimitiveType.Cube); g.name = nombre;
            g.transform.SetParent(padre, true); g.transform.position = pos; g.transform.localScale = tam;
            g.GetComponent<MeshRenderer>().sharedMaterial = m;
        }

        static void AreaLuz(Transform padre, string nombre, Vector3 pos, Quaternion rot, Vector2 tam, Color color, float lumenes, bool sombras)
        {
            var g = new GameObject(nombre); g.transform.SetParent(padre, false); g.transform.SetPositionAndRotation(pos, rot);
            var l = g.AddComponent<Light>(); l.type = LightType.Rectangle; l.areaSize = tam; l.color = color;
            l.lightUnit = LightUnit.Lumen; l.intensity = lumenes; l.range = 12f; l.shadows = sombras ? LightShadows.Soft : LightShadows.None;
            g.AddComponent<HDAdditionalLightData>();
        }

        static Material Mat(string nombre, Color color, float liso, Color? emision = null)
        {
            if (!AssetDatabase.IsValidFolder(MAT)) AssetDatabase.CreateFolder("Assets/Art/Hospital", "Materiales_Cuarto");
            string ruta = $"{MAT}/{nombre}.mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(ruta);
            if (!m) { m = new Material(Shader.Find("HDRP/Lit")); AssetDatabase.CreateAsset(m, ruta); }
            m.SetColor("_BaseColor", color); m.SetFloat("_Smoothness", liso); m.SetFloat("_Metallic", 0f);
            if (emision.HasValue) { m.SetColor("_EmissiveColor", emision.Value); m.SetFloat("_UseEmissiveIntensity", 0f); }
            HDMaterial.ValidateMaterial(m); EditorUtility.SetDirty(m);
            return m;
        }
    }
}
