using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using EstanDentro.Breathing;
using EstanDentro.Network;
using EstanDentro.Audio;

namespace EstanDentro.UI
{
    public partial class MainMenuController : MonoBehaviour
    {
        // Fonts compartidas con otras pantallas (LoadingScreenController, etc).
        // Se setean en Awake() y persisten via static aunque MainMenu se descargue.
        public static Font SharedTitleFont { get; private set; }
        public static Font SharedBodyFont { get; private set; }

        // Audio UI compartido para que SettingsOverlay (creado dinamicamente sin Inspector)
        // pueda reproducir clicks/hovers usando los mismos clips del menu.
        public static AudioClip SharedUIClickClip { get; private set; }
        public static AudioClip SharedUIHoverClip { get; private set; }
        public static AudioClip SharedUIBackClip { get; private set; }
        public static float SharedUIClickVolume { get; private set; } = 0.85f;
        public static float SharedUIHoverVolume { get; private set; } = 0.55f;

        public static void PlaySharedUIClick()
        {
            if (SharedUIClickClip == null || AudioManager.Instance == null) return;
            AudioManager.Instance.PlayUI(SharedUIClickClip, SharedUIClickVolume);
        }

        public static void PlaySharedUIHover()
        {
            if (SharedUIHoverClip == null || AudioManager.Instance == null) return;
            AudioManager.Instance.PlayUI(SharedUIHoverClip, SharedUIHoverVolume);
        }

        public static void PlaySharedUIBack()
        {
            if (SharedUIBackClip == null || AudioManager.Instance == null) return;
            AudioManager.Instance.PlayUI(SharedUIBackClip, SharedUIClickVolume);
        }

        [Header("Audio UI (se tocan via AudioManager.PlayUI)")]
        [SerializeField] private AudioClip uiClickClip;
        [SerializeField] private AudioClip uiHoverClip;
        [SerializeField] private AudioClip uiBackClip;
        [SerializeField, Range(0f, 1f)] private float uiClickVolume = 0.85f;
        [SerializeField, Range(0f, 1f)] private float uiHoverVolume = 0.55f;

        [Header("Texto")]
        [SerializeField] private string gameTitle = "ESTAN DENTRO";
        [SerializeField] private string gameSubtitle = "Lo que no puedo ver";
        [SerializeField] private string versionLabel = "Capitulo 1 - prototipo";

        [Header("Carga")]
        [SerializeField] private string playSceneName = "Colegio";         // Henry 20-oct: empezar de una vez en el salón 4°B
        [SerializeField] private string prologoSceneName = "Prologo";      // NUEVA PARTIDA > "Con el prólogo"
        [SerializeField] private string continuarSceneName = "Colegio";

        [Header("Tipografia (opcional - asignar .ttf desde Inspector)")]
        [SerializeField, Tooltip("Fuente del titulo grande. Recomendado: Creepster de Google Fonts. Vacio = LegacyRuntime.")]
        private Font titleFont;
        [SerializeField, Tooltip("Fuente del subtitulo y cuerpo. Recomendado: Special Elite o IM Fell English. Vacio = LegacyRuntime.")]
        private Font bodyFont;

        [Header("Imagen de fondo (Outlast / Visage / Madison style)")]
        [SerializeField, Tooltip("Sprite de la imagen de fondo. Idealmente screenshot del aula con iluminacion dramatica. Vacio = gradiente solo.")]
        private Sprite backgroundImage;
        [SerializeField, Tooltip("Tinte sobre la imagen. Color * imagen. Blanco (1,1,1,1) = sin tinte, imagen tal cual.")]
        private Color backgroundImageTint = new Color(1f, 1f, 1f, 1f);
        [SerializeField, Tooltip("Activa paneo lento Ken Burns sobre la imagen.")]
        private bool kenBurnsPan = true;
        [SerializeField, Tooltip("Velocidad del paneo Ken Burns (mas lento = mas atmosferico).")]
        private float kenBurnsSpeed = 0.04f;
        [SerializeField, Tooltip("Magnitud del zoom Ken Burns (0.05 = 5% extra de zoom).")]
        private float kenBurnsZoom = 0.05f;
        [SerializeField, Tooltip("Capa de color encima de la imagen. Alpha bajo = imagen mas brillante.")]
        private Color backgroundOverlayColor = new Color(0f, 0f, 0f, 0.10f);
        [SerializeField, Range(0f, 1f), Tooltip("Slider directo del alpha del overlay. 0 = sin oscurecer, 1 = totalmente negro.")]
        private float backgroundOverlayAlpha = 0.10f;
        [SerializeField, Range(0f, 1f), Tooltip("Slider directo del alpha de la vignette. 0 = sin vignette, 1 = bordes negros totales.")]
        private float vignetteAlpha = 0.6f;

        [Header("Efectos sutiles")]
        [SerializeField, Tooltip("Activa el grano de pelicula sobre todo. POR DEFECTO APAGADO.")]
        private bool noiseEnabled = false;
        [SerializeField, Range(0f, 0.3f), Tooltip("Intensidad del grano. Solo aplica si noiseEnabled=true.")]
        private float noiseAlpha = 0.02f;

        [Header("Glitch en bandas (estilo señal corrupta)")]
        [SerializeField, Tooltip("Activa el sistema de bandas horizontales que aparecen brevemente.")]
        private bool intenseGlitchEnabled = true;
        [SerializeField] private float intenseGlitchMinInterval = 2.5f;
        [SerializeField] private float intenseGlitchMaxInterval = 6f;
        [SerializeField, Tooltip("Duracion de cada burst de bandas.")]
        private float intenseGlitchDuration = 0.08f;
        [SerializeField, Tooltip("Cantidad MAXIMA de bandas pre-creadas (entre 2 y este numero aparecen aleatorias en cada glitch).")]
        private int glitchBandCount = 5;
        [SerializeField, Tooltip("Altura minima de una banda en pixeles.")]
        private float glitchBandMinHeight = 12f;
        [SerializeField, Tooltip("Altura maxima de una banda en pixeles.")]
        private float glitchBandMaxHeight = 70f;
        [SerializeField, Tooltip("Colores random que toman las bandas. Solo negro para look sobrio.")]
        private Color[] intenseGlitchColors = new Color[] {
            new Color(0.0f, 0.0f, 0.0f, 0.92f) // negro / corte de señal
        };
        [SerializeField, Range(0f, 30f), Tooltip("Pixeles de desplazamiento sutil del fondo cuando ocurre un glitch (como el del titulo).")]
        private float backgroundGlitchShift = 6f;

        [Header("Paleta")]
        [SerializeField] private Color backgroundTopColor = new Color(0.025f, 0.02f, 0.025f, 1f);
        [SerializeField] private Color backgroundBottomColor = new Color(0.06f, 0.025f, 0.03f, 1f);
        [SerializeField] private Color titleColor = new Color(0.92f, 0.89f, 0.83f, 1f);
        [SerializeField] private Color subtitleColor = new Color(0.78f, 0.62f, 0.22f, 0.85f);
        [SerializeField] private Color bodyColor = new Color(0.92f, 0.89f, 0.83f, 0.95f);
        [SerializeField] private Color buttonNormalColor = new Color(0f, 0f, 0f, 0.65f);
        [SerializeField] private Color buttonHoverColor = new Color(0.85f, 0.7f, 0.28f, 0.78f);
        [SerializeField] private Color buttonPressedColor = new Color(0.62f, 0.12f, 0.12f, 0.9f);
        [SerializeField] private Color buttonTextColor = new Color(0.95f, 0.93f, 0.85f, 1f);
        [SerializeField] private Color vignetteColor = new Color(0.08f, 0.0f, 0.0f, 0.6f);
        [SerializeField] private Color glitchColor = new Color(0.95f, 0.25f, 0.25f, 1f);

        [Header("Layout")]
        [SerializeField] private float buttonWidth = 380f;
        [SerializeField] private float buttonHeight = 64f;
        [SerializeField] private float buttonSpacing = 18f;

        [Header("Animacion")]
        [SerializeField, Tooltip("Segundos del fade-in inicial del menu.")] private float fadeInSeconds = 1.8f;
        [SerializeField, Tooltip("Escala del boton seleccionado. 1.0 = sin pulso.")] private float selectedButtonScale = 1.06f;
        [SerializeField, Tooltip("Velocidad del lerp de la animacion del boton seleccionado.")] private float selectedLerpSpeed = 12f;
        [SerializeField, Tooltip("Velocidad del pulso lento del titulo.")] private float titlePulseSpeed = 1.2f;
        [SerializeField, Tooltip("Amplitud del pulso del titulo (alpha).")] private float titlePulseAmplitude = 0.06f;
        [SerializeField, Tooltip("Min segundos entre glitches del titulo.")] private float glitchMinInterval = 1.5f;
        [SerializeField, Tooltip("Max segundos entre glitches del titulo.")] private float glitchMaxInterval = 4f;
        [SerializeField, Tooltip("Duracion de un glitch.")] private float glitchDuration = 0.08f;
        [SerializeField, Tooltip("Maximo desplazamiento en pixeles del glitch.")] private float glitchMaxShift = 8f;

        private Canvas canvas;
        private CanvasGroup canvasGroup;
        private Button playButton;
        private Button explorarButton;
        private Button continueButton;
        private Text continueHintText;
        private Button settingsButton;
        private Button quitButton;
        private RectTransform[] buttonRTs;
        private Text titleText;
        private RectTransform titleRT;
        private Vector2 titleAnchoredOriginalPos;
        private float nextGlitchTime;
        private float glitchEndsAt;
        private RectTransform backgroundImageRT;
        private float nextIntenseGlitchTime;
        private float intenseGlitchEndsAt;
        private GameObject[] glitchBandGOs;
        private Image[] glitchBandImgs;
        private RectTransform[] glitchBandRTs;
        private Vector2 backgroundGlitchOffset;
        private CanvasGroup menuPanelGroup;
        private Transform menuPanelTransform;

        private void Awake()
        {
            // Registrar fuentes en el static para que el LoadingScreenController las use
            // (se mantiene aunque MainMenu se descargue — Font es un asset, sobrevive).
            SharedTitleFont = titleFont;
            SharedBodyFont = bodyFont;
            SharedUIClickClip = uiClickClip;
            SharedUIHoverClip = uiHoverClip;
            SharedUIBackClip = uiBackClip;
            SharedUIClickVolume = uiClickVolume;
            SharedUIHoverVolume = uiHoverVolume;

            EnsureCamera();
            EnsureEventSystem();
            BuildUI();
            Settings.ApplyAll();
        }

        private void Start()
        {
            // Selecciona el primer boton para navegacion con teclado/gamepad
            EventSystem.current?.SetSelectedGameObject(playButton.gameObject);
            // Asegura tiempo normal y mouse visible en el menu
            EstanDentro.UI.Pausa.Reiniciar();
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            // El boton "Continuar" empieza oculto y solo se muestra si el jugador tiene partidas guardadas.
            RefreshContinueButton();

            // Fade-in
            StartCoroutine(FadeInRoutine());
        }

        // Habilita/deshabilita el boton "Continuar" segun si el jugador tiene partidas en BD.
        // Si no hay (offline o lista vacia) el boton queda visible pero gris + texto "(sin partidas guardadas)".
        private void RefreshContinueButton()
        {
            if (continueButton == null) return;
            // Estado por default: deshabilitado con mensaje (mientras llega el GET)
            SetContinueState(enabled: false, hint: "(verificando...)");

            if (!GameSession.IsOnline)
            {
                SetContinueState(enabled: false, hint: "(sin conexion)");
                return;
            }

            ApiClient.Instance.GetAllPartidas(
                partidas =>
                {
                    int jugadorId = GameSession.CurrentJugadorId;
                    int countMias = 0;
                    foreach (var p in partidas)
                    {
                        if (p.idJugador == jugadorId) countMias++;
                    }
                    Debug.Log($"[MainMenu] GET partidas OK. Total={partidas.Length}, mias (idJugador={jugadorId})={countMias}.");
                    if (countMias > 0) SetContinueState(enabled: true, hint: "");
                    else SetContinueState(enabled: false, hint: "(sin partidas guardadas)");
                },
                err =>
                {
                    Debug.LogWarning($"[MainMenu] No se pudo cargar partidas para decidir 'Continuar': {err}");
                    SetContinueState(enabled: false, hint: "(sin conexion)");
                }
            );
        }

        private void SetContinueState(bool enabled, string hint)
        {
            if (continueButton != null) continueButton.interactable = enabled;
            if (continueHintText != null)
            {
                continueHintText.text = hint;
                continueHintText.gameObject.SetActive(!string.IsNullOrEmpty(hint));
            }
        }

        // Recalcula las posiciones Y de los botones del menu, saltando los inactivos
        // para que no quede un hueco visible cuando "Continuar" esta oculto.
        private void RelayoutButtons()
        {
            const float startY = -40f;
            Button[] order = { playButton, explorarButton, continueButton, settingsButton, quitButton };
            int visibleIdx = 0;
            string debugStr = "[MainMenu] RelayoutButtons: ";
            foreach (var btn in order)
            {
                if (btn == null) { debugStr += $"{(btn == playButton ? "play" : btn == continueButton ? "continue" : btn == settingsButton ? "settings" : "quit")}=NULL, "; continue; }
                if (!btn.gameObject.activeSelf) { debugStr += $"{btn.name}=hidden, "; continue; }
                var rt = btn.GetComponent<RectTransform>();
                float y = startY - visibleIdx * (buttonHeight + buttonSpacing);
                rt.anchoredPosition = new Vector2(0f, y);
                debugStr += $"{btn.name}=slot{visibleIdx}(y={y:F0}), ";
                visibleIdx++;
            }
            Debug.Log(debugStr);
        }

        private IEnumerator FadeInRoutine()
        {
            canvasGroup.alpha = 0f;
            float t = 0f;
            while (t < fadeInSeconds)
            {
                t += Time.unscaledDeltaTime;
                canvasGroup.alpha = Mathf.Clamp01(t / fadeInSeconds);
                yield return null;
            }
            canvasGroup.alpha = 1f;
        }

        private void EnsureCamera()
        {
            var existing = FindFirstObjectByType<Camera>();
            if (existing != null) return;
            var go = new GameObject("MainMenu_Camera");
            var cam = go.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = backgroundTopColor;
            cam.cullingMask = 0;
            cam.orthographic = true;
            go.tag = "MainCamera";
            if (FindFirstObjectByType<AudioListener>() == null)
                go.AddComponent<AudioListener>();
        }

        // ---------- handlers ----------

        public void OnPlayClicked()
        {
            // Flow: JUGAR -> CALIBRACION (en este mismo MainMenu) -> CINEMATICA -> LOADING -> juego.
            // La calibracion no debe invadir el gameplay: corre aqui antes de cargar la cinematica.
            // Henry 03-nov: antes de empezar se elige si ver el prólogo o ir directo al colegio (MainMenuController.NuevaPartida.cs)
            HideMenuPanel();
            MostrarEleccion();
        }

        /// <summary>El colegio entero sin la historia: puertas abiertas, sin Observador, mapa con viaje rápido (Colegio/Exploracion.cs).</summary>
        public void OnExplorarClicked()
        {
            HideMenuPanel();
            if (BreathingInputProvider.Instance == null) new GameObject("__BreathingInputProvider").AddComponent<BreathingInputProvider>();
            Cursor.lockState = CursorLockMode.Locked; Cursor.visible = false;
            EstanDentro.UI.Pausa.Reiniciar();
            Inventory.Inventory.NuevaPartida();
            EstanDentro.Colegio.Exploracion.Empezar();
            SceneManager.LoadScene(playSceneName);
        }

        public void OnContinueClicked()
        {
            PartidasOverlay.Open(
                onResume: (idPartida, fechaInicio, capituloAlcanzado) =>
                {
                    HideMenuPanel();
                    StartCoroutine(RunCalibrationThenResume(idPartida, fechaInicio, capituloAlcanzado));
                },
                onClose: () => { /* el overlay se cerro, no hay que hacer nada extra */ }
            );
        }

        // Igual que RunCalibrationThenLoad pero NO crea partida nueva — reutiliza el idPartida
        // que vino de la lista (partida vieja, posiblemente Completada o Abandonada).
        private IEnumerator RunCalibrationThenResume(int idPartida, System.DateTime fechaInicioOriginal, int capituloAlcanzado)
        {
            // 1. BreathingInputProvider
            if (BreathingInputProvider.Instance == null)
            {
                var providerGo = new GameObject("__BreathingInputProvider");
                providerGo.AddComponent<BreathingInputProvider>();
            }

            // 2. (sin calibrar el micrófono: respirar ahora es mantener Q)
            yield return null;

            // 3. Reusar idPartida viejo (no POST nueva)
            GameSession.ResumePartida(idPartida, fechaInicioOriginal);
            Debug.Log($"[MainMenu] Retomando idPartida={idPartida} (capituloAlcanzado={capituloAlcanzado}).");

            // 4. Cargar la escena del capitulo. Por ahora solo Cap 1 esta implementado;
            //    cuando haya Cap 2/3 mapear capituloAlcanzado a la escena correspondiente.
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            EstanDentro.UI.Pausa.Reiniciar();
            Inventory.Inventory.NuevaPartida();
            SceneManager.LoadScene(continuarSceneName);
        }

        private IEnumerator RunCalibrationThenLoad(string escena)
        {
            // 1. Asegurar que existe BreathingInputProvider (singleton). Si no esta, lo creamos.
            if (BreathingInputProvider.Instance == null)
            {
                var providerGo = new GameObject("__BreathingInputProvider");
                providerGo.AddComponent<BreathingInputProvider>();
            }

            // 2. (sin calibrar el micrófono: respirar ahora es mantener Q, no hace falta micrófono)

            // 3. Crear la partida en la API (best-effort).
            //    Si no hay jugador (modo offline), saltar. Si la API no responde, continuar igual.
            yield return CreatePartidaBestEffort();

            // 4. Continuar al cinematica DIRECTAMENTE (sin loading screen).
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            EstanDentro.UI.Pausa.Reiniciar(); // por si vinimos de un Time.timeScale=0 de la calibracion
            Inventory.Inventory.NuevaPartida();
            SceneManager.LoadScene(escena);
        }

        private IEnumerator CreatePartidaBestEffort()
        {
            // Reset contadores antes de cualquier cosa (la partida arranca limpia)
            GameSession.ResetForNewPartida();

            // Sin jugador (la API fallo al crear el auto-perfil) => skip POST silenciosamente.
            if (!GameSession.IsOnline)
            {
                Debug.LogWarning("[MainMenu] Sin IdJugador. Partida se juega offline (no se persiste).");
                yield break;
            }

            System.DateTime now = System.DateTime.UtcNow;
            var data = new PartidaCreateDto
            {
                idJugador = GameSession.CurrentJugadorId,
                nombrePartida = "Partida " + now.ToString("yyyy-MM-dd HH:mm"),
                fechaInicio = now.ToString("o"), // ISO 8601 UTC
                estado = 0,                       // EnCurso
                capituloAlcanzado = 1,
                tiempoSegundos = 0
            };

            bool finished = false;
            ApiClient.Instance.CreatePartida(
                data,
                response =>
                {
                    GameSession.CurrentPartidaId = response.idPartida;
                    GameSession.PartidaStartTime = now;
                    Debug.Log($"[MainMenu] Partida creada idPartida={response.idPartida}");
                    finished = true;
                },
                error =>
                {
                    Debug.LogWarning($"[MainMenu] No se pudo crear partida en API. Modo offline para esta sesion. {error}");
                    finished = true;
                }
            );

            // Esperar respuesta (max ~6s — el ApiClient ya tiene timeout interno de 5s)
            float waited = 0f;
            while (!finished && waited < 6f) { waited += Time.unscaledDeltaTime; yield return null; }
        }

        /// <summary>Util publica para tocar SFX UI desde botones de back/cancel.</summary>
        public void PlayBackSound() => PlayUiClip(uiBackClip, uiClickVolume);

        private void PlayUiClip(AudioClip clip, float volume)
        {
            if (clip == null) return;
            if (AudioManager.Instance != null) AudioManager.Instance.PlayUI(clip, volume);
        }

        public void OnSettingsClicked()
        {
            Debug.Log("[MainMenu] OnSettingsClicked - hide menu, open settings");
            HideMenuPanel();
            // transparentBg: false → fondo 100% negro, no se ve la imagen del menu detras.
            SettingsOverlay.Open(onClose: ShowMenuPanel, transparentBg: false);
        }

        private void HideMenuPanel()
        {
            Debug.Log($"[MainMenu] HideMenuPanel. group={(menuPanelGroup != null ? "ok" : "NULL")}");
            if (menuPanelGroup == null) return;
            menuPanelGroup.alpha = 0f;
            menuPanelGroup.interactable = false;
            menuPanelGroup.blocksRaycasts = false;
        }

        private void ShowMenuPanel()
        {
            Debug.Log($"[MainMenu] ShowMenuPanel. group={(menuPanelGroup != null ? "ok" : "NULL")} canvas.enabled={(canvas != null ? canvas.enabled.ToString() : "NULL")} canvasGroup.alpha={(canvasGroup != null ? canvasGroup.alpha.ToString() : "NULL")}");
            if (menuPanelGroup == null) return;
            menuPanelGroup.alpha = 1f;
            menuPanelGroup.interactable = true;
            menuPanelGroup.blocksRaycasts = true;
            // Necesitamos 1 frame de delay para que EventSystem y el InputSystemUIInputModule
            // procesen el cambio de canvas antes de re-seleccionar. Sin el delay, el gamepad
            // pierde el foco aunque SetSelectedGameObject se llame con un boton valido.
            StartCoroutine(RestoreSelectionNextFrame());
        }

        private IEnumerator RestoreSelectionNextFrame()
        {
            yield return null; // un frame
            if (EventSystem.current == null) yield break;
            // Priorizar continueButton si esta interactuable, sino settingsButton
            GameObject target = (continueButton != null && continueButton.interactable)
                ? continueButton.gameObject
                : (settingsButton != null ? settingsButton.gameObject : null);
            if (target != null)
            {
                EventSystem.current.SetSelectedGameObject(null);
                yield return null;
                EventSystem.current.SetSelectedGameObject(target);
            }
        }

        // Auto-restaurar seleccion cuando el usuario presiona gamepad sin tener nada seleccionado.
        // Esto pasa cuando el mouse hace click en zona vacia o un overlay se cierra y el
        // EventSystem queda null. Permite que mouse y gamepad coexistan sin que el mando se
        // "muera" despues de cualquier click de mouse. Llamado desde Update existente.
        private void AutoRestoreSelectionIfLost()
        {
            if (EventSystem.current == null) return;
            if (EventSystem.current.currentSelectedGameObject != null) return;
            if (menuPanelGroup == null || !menuPanelGroup.interactable) return;

            var gp = Gamepad.current;
            var kb = Keyboard.current;
            bool gamepadNav = gp != null && (
                gp.dpad.up.wasPressedThisFrame || gp.dpad.down.wasPressedThisFrame ||
                gp.dpad.left.wasPressedThisFrame || gp.dpad.right.wasPressedThisFrame ||
                gp.leftStick.up.wasPressedThisFrame || gp.leftStick.down.wasPressedThisFrame ||
                gp.buttonSouth.wasPressedThisFrame);
            bool keyboardNav = kb != null && (
                kb.upArrowKey.wasPressedThisFrame || kb.downArrowKey.wasPressedThisFrame ||
                kb.wKey.wasPressedThisFrame || kb.sKey.wasPressedThisFrame ||
                kb.tabKey.wasPressedThisFrame);
            if (!gamepadNav && !keyboardNav) return;

            GameObject target = (continueButton != null && continueButton.interactable)
                ? continueButton.gameObject
                : (settingsButton != null ? settingsButton.gameObject : null);
            if (target != null) EventSystem.current.SetSelectedGameObject(target);
        }

        public void OnQuitClicked()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

    }
}
