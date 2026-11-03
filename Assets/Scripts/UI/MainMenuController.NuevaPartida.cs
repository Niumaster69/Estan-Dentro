using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace EstanDentro.UI
{
    /// <summary>
    /// NUEVA PARTIDA pregunta cómo empezar (Henry 03-nov): con el prólogo en el carro (quien quiere entender la historia)
    /// o directo al colegio (quien solo quiere probarlo). Reemplaza el botón PRÓLOGO suelto del menú.
    /// </summary>
    public partial class MainMenuController
    {
        private CanvasGroup eleccionGroup;
        private Button btnConPrologo, btnSinPrologo, btnVolverEleccion;

        private void ConstruirEleccion()
        {
            var panelGo = new GameObject("EleccionNuevaPartida", typeof(RectTransform));
            var panelRT = panelGo.GetComponent<RectTransform>();
            panelRT.SetParent(canvas.transform, false);
            panelRT.anchorMin = Vector2.zero;
            panelRT.anchorMax = Vector2.one;
            panelRT.offsetMin = Vector2.zero;
            panelRT.offsetMax = Vector2.zero;
            eleccionGroup = panelGo.AddComponent<CanvasGroup>();

            // los constructores del menú cuelgan todo de menuPanelTransform: se apunta al panel un momento
            var antes = menuPanelTransform;
            menuPanelTransform = panelGo.transform;

            MakeMenuText("EleccionTitulo", "¿Cómo quieres empezar?", 56, FontStyle.Bold, titleColor,
                new Vector2(0f, 200f), new Vector2(1200, 90), useTitleFont: true);
            btnConPrologo = MakeMenuButton("Btn_ConPrologo", "CON EL PRÓLOGO", new Vector2(0f, 60f), () => Empezar(conPrologo: true));
            MakeMenuText("EleccionConPrologo", "La historia completa: Mateo y su papá en el carro, antes de todo. (Recomendado)",
                18, FontStyle.Italic, bodyColor, new Vector2(0f, 60f - buttonHeight * 0.5f - 18f), new Vector2(900, 26), useTitleFont: false);
            btnSinPrologo = MakeMenuButton("Btn_SinPrologo", "DIRECTO AL COLEGIO", new Vector2(0f, -70f), () => Empezar(conPrologo: false));
            MakeMenuText("EleccionSinPrologo", "Empiezas despertando en el salón 4°B. El prólogo se puede ver luego.",
                18, FontStyle.Italic, bodyColor, new Vector2(0f, -70f - buttonHeight * 0.5f - 18f), new Vector2(900, 26), useTitleFont: false);
            btnVolverEleccion = MakeMenuButton("Btn_VolverEleccion", "VOLVER", new Vector2(0f, -220f), CerrarEleccion);

            menuPanelTransform = antes;
            SetupNavigation(btnConPrologo, btnSinPrologo, btnVolverEleccion);
            MostrarGrupo(eleccionGroup, false);
        }

        private void MostrarEleccion()
        {
            MostrarGrupo(eleccionGroup, true);
            EventSystem.current?.SetSelectedGameObject(btnConPrologo.gameObject);
        }

        private void CerrarEleccion()
        {
            PlayBackSound();
            MostrarGrupo(eleccionGroup, false);
            ShowMenuPanel();
        }

        /// <summary>Lo usa también la prueba automática (pasa por el prólogo).</summary>
        public void OnPrologoClicked() => Empezar(conPrologo: true);

        private void Empezar(bool conPrologo)
        {
            MostrarGrupo(eleccionGroup, false);
            HideMenuPanel();
            StartCoroutine(RunCalibrationThenLoad(conPrologo ? prologoSceneName : playSceneName));
        }

        /// <summary>Escape / B del mando vuelven al menú mientras se elige.</summary>
        private void UpdateEleccion()
        {
            if (eleccionGroup == null || !eleccionGroup.interactable) return;
            var kb = Keyboard.current; var gp = Gamepad.current;
            if ((kb != null && kb.escapeKey.wasPressedThisFrame) || (gp != null && gp.buttonEast.wasPressedThisFrame)) CerrarEleccion();
        }

        private static void MostrarGrupo(CanvasGroup g, bool si)
        {
            if (g == null) return;
            g.alpha = si ? 1f : 0f;
            g.interactable = si;
            g.blocksRaycasts = si;
        }
    }
}
