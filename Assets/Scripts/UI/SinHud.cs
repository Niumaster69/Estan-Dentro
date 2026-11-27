using UnityEngine;

namespace EstanDentro.UI
{
    /// <summary>
    /// Arranque con "-sinhud": oculta toda la interfaz en pantalla (textos, pistas, inventario, manos del HUD) para grabar
    /// tomas limpias de tráiler. Sin el argumento no hace nada.
    /// </summary>
    public class SinHud : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Iniciar()
        {
            if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-sinhud") < 0) return;
            var go = new GameObject("SinHud"); DontDestroyOnLoad(go); go.AddComponent<SinHud>();
        }

        void LateUpdate()
        {
            foreach (var c in FindObjectsByType<Canvas>(FindObjectsSortMode.None))
                if (c.enabled && c.isRootCanvas && c.renderMode != RenderMode.WorldSpace && !EsVelo(c)) c.enabled = false;
        }

        /// <summary>Se dejan los velos a pantalla completa (fundidos a negro/blanco) para que las transiciones del juego sigan.</summary>
        static bool EsVelo(Canvas c)
        {
            var n = c.gameObject.name.ToLowerInvariant();
            return n.Contains("fundido") || n.Contains("fade") || n.Contains("transicion") || n.Contains("deshacer");
        }
    }
}
