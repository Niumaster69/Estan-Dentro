using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using EstanDentro.Breathing;
using EstanDentro.Network;

namespace EstanDentro.UI
{
    public partial class SettingsOverlay : MonoBehaviour
    {
        private static SettingsOverlay instance;

        public enum SettingsTab { Audio, Video, Controles, Mic, Perfil }

        [Header("Visual")]
        [SerializeField] private Color bgColor = new Color(0f, 0f, 0f, 1f);
        [SerializeField] private Color panelColor = new Color(0.06f, 0.05f, 0.05f, 0.97f);
        [SerializeField] private Color panelBorderColor = new Color(0.85f, 0.7f, 0.28f, 0.55f);
        [SerializeField] private Color titleColor = new Color(0.92f, 0.89f, 0.83f, 1f);
        [SerializeField] private Color textColor = new Color(0.92f, 0.89f, 0.83f, 0.95f);
        [SerializeField] private Color labelColor = new Color(0.92f, 0.89f, 0.83f, 0.7f);
        [SerializeField] private Color sliderBgColor = new Color(0.12f, 0.10f, 0.10f, 0.9f);
        [SerializeField] private Color sliderFillColor = new Color(0.85f, 0.7f, 0.28f, 0.95f);
        [SerializeField] private Color sliderHandleColor = new Color(0.95f, 0.93f, 0.85f, 1f);
        [SerializeField] private Color buttonNormalColor = new Color(0.10f, 0.10f, 0.10f, 0.9f);
        [SerializeField] private Color buttonHoverColor = new Color(0.85f, 0.7f, 0.28f, 0.7f);
        [SerializeField] private Color buttonPressedColor = new Color(0.62f, 0.12f, 0.12f, 0.9f);
        [SerializeField] private Color rowSelectedColor = new Color(0.85f, 0.7f, 0.28f, 0.18f);
        [SerializeField] private Color descColor = new Color(0.85f, 0.7f, 0.28f, 0.85f);

        [Header("Layout (fullscreen, sin caja modal)")]
        [SerializeField] private float contentWidth = 1100f;
        [SerializeField] private float rowHeight = 64f;
        [SerializeField] private float labelColWidth = 320f;
        [SerializeField] private float controlColWidth = 500f;
        [SerializeField] private float valueColWidth = 110f;
        [SerializeField] private float rowStaggerDelay = 0.04f;
        [SerializeField, Tooltip("Y donde empieza el titulo (positivo = arriba).")]
        private float titleY = 400f;
        [SerializeField, Tooltip("Y de la fila de tabs (entre titulo y contenido).")]
        private float tabsY = 270f;
        [SerializeField, Tooltip("Y donde empieza la primera fila del contenido del tab activo.")]
        private float firstRowY = 130f;
        [SerializeField, Tooltip("Y de la descripcion del control activo.")]
        private float descriptionY = -290f;
        [SerializeField, Tooltip("Y de los botones inferiores.")]
        private float bottomButtonsY = -380f;

        [Header("Tabs")]
        [SerializeField] private float tabWidth = 180f;
        [SerializeField] private float tabHeight = 100f;
        [SerializeField] private float tabSpacing = 14f;
        [SerializeField] private float tabCircleSize = 56f;
        [SerializeField, Tooltip("Circulo del tab inactivo (relleno oscuro casi transparente).")]
        private Color tabCircleInactiveColor = new Color(0.10f, 0.09f, 0.09f, 0.85f);
        [SerializeField, Tooltip("Circulo del tab cuando esta seleccionado por mouse/teclado pero no es el activo.")]
        private Color tabCircleHoverColor = new Color(0.20f, 0.16f, 0.10f, 0.9f);
        [SerializeField, Tooltip("Circulo del tab activo (relleno ambar pleno).")]
        private Color tabCircleActiveColor = new Color(0.85f, 0.7f, 0.28f, 1f);
        [SerializeField] private Color tabIconActiveColor = new Color(0.05f, 0.04f, 0.02f, 1f);
        [SerializeField] private Color tabIconHoverColor = new Color(0.96f, 0.85f, 0.42f, 1f);
        [SerializeField] private Color tabIconInactiveColor = new Color(0.65f, 0.6f, 0.55f, 0.85f);
        [SerializeField] private Color tabLabelActiveColor = new Color(0.96f, 0.85f, 0.42f, 1f);
        [SerializeField] private Color tabLabelHoverColor = new Color(0.96f, 0.85f, 0.42f, 1f);
        [SerializeField] private Color tabLabelInactiveColor = new Color(0.6f, 0.55f, 0.5f, 0.7f);
        [SerializeField] private Color tabUnderlineColor = new Color(0.85f, 0.7f, 0.28f, 1f);

        // ---------- estado runtime ----------

        private struct Row
        {
            public GameObject rowGo;
            public Image bg;
            public Selectable control;
            public Text label;
            public Text valueLabel;
            public string description;
            public SettingsTab tab;
        }

        private struct TabButton
        {
            public SettingsTab tab;
            public Button button;
            public Image circleBg;
            public Text iconText;
            public Text labelText;
            public RectTransform underline;
        }

        private List<Row> rows = new List<Row>();
        private List<TabButton> tabs = new List<TabButton>();
        private SettingsTab currentTab = SettingsTab.Audio;
        private Canvas canvas;
        private Image bgImage;
        private RectTransform panel;
        private Slider volumeSlider, musicSlider, sfxSlider, cinematicSlider, voiceSlider;
        private Slider mouseSlider, gamepadSlider, brightnessSlider, calidadSlider;
        private Text calidadValueText;
        private Text volumeValueText, musicValueText, sfxValueText, cinematicValueText, voiceValueText;
        private Text mouseValueText, gamepadValueText, brightnessValueText;
        private Toggle invertYToggle;
        private Image invertYBgImg;
        private RectTransform invertYIndRT;
        private Toggle pantallaToggle;
        private Image pantallaBgImg;
        private RectTransform pantallaIndRT;
        private const float SWITCH_OFF_X = 14f;
        private const float SWITCH_ON_X = 50f;

        // ---------- Perfil tab (embedded) ----------
        private GameObject perfilContent;
        private InputField perfilNombresInput;
        private Button perfilEditButton;
        private Text perfilEditButtonLabel;
        private Text perfilStatsText;
        private RectTransform perfilHistoryContent;
        private Text perfilHistoryEmptyText;
        private Text perfilStatusText;
        private bool perfilEditing;
        private string perfilNombresOriginal;
        private JugadorDto perfilCurrentJugador;
        private PartidaDto[] perfilCurrentPartidas;
        private LogroXPartidaDto[] perfilCurrentLogroXPartida;
        private int perfilPendingApiCalls;
        private bool perfilHadAnyError;
        // Colores para historial (mismo lenguaje que ProfileOverlay)
        private static readonly Color PERFIL_ROW_EVEN = new Color(1f, 1f, 1f, 0.04f);
        private static readonly Color PERFIL_ROW_ODD = new Color(1f, 1f, 1f, 0f);
        private static readonly Color PERFIL_COMPLETADA = new Color(0.55f, 0.85f, 0.45f, 1f);
        private static readonly Color PERFIL_ABANDONADA = new Color(0.85f, 0.45f, 0.45f, 1f);
        private static readonly Color PERFIL_ENCURSO = new Color(0.85f, 0.7f, 0.28f, 1f);
        private Button micTestButton;
        private Text micTestStatusText;
        private RectTransform micLevelBarFillRT;
        private float micLevelBarBaseWidth;
        private bool micTestActive;
        private Text descriptionText;
        private float prevTimeScale;
        private CursorLockMode prevCursorLock;
        private bool prevCursorVisible;
        private bool consumeInputThisFrame;
        private System.Action onCloseCallback;
        private static readonly Color SELECTED_LABEL_COLOR = new Color(0.96f, 0.85f, 0.42f, 1f);

        // ---------- public API ----------

        public static void Open(System.Action onClose = null, bool transparentBg = false)
        {
            EnsureInstance();
            if (instance.canvas.gameObject.activeSelf) return;
            instance.LoadValuesIntoUI();
            EstanDentro.UI.Pausa.Pedir(instance);
            instance.prevCursorLock = Cursor.lockState;
            instance.prevCursorVisible = Cursor.visible;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            if (instance.bgImage != null)
                instance.bgImage.color = transparentBg ? new Color(0, 0, 0, 0) : instance.bgColor;
            instance.canvas.gameObject.SetActive(true);
            instance.consumeInputThisFrame = true;
            instance.onCloseCallback = onClose;
            OverlayBlocker.Register();
            // Siempre arrancar en tab Audio al abrir.
            instance.SwitchTab(SettingsTab.Audio);
            instance.StartCoroutine(instance.AnimateRowsIn());
        }

        public static void Close()
        {
            if (instance == null || !instance.canvas.gameObject.activeSelf) return;
            MainMenuController.PlaySharedUIBack();
            instance.StopMicTest();
            instance.canvas.gameObject.SetActive(false);
            EventSystem.current?.SetSelectedGameObject(null);
            EstanDentro.UI.Pausa.Soltar(instance);
            Cursor.lockState = instance.prevCursorLock;
            Cursor.visible = instance.prevCursorVisible;
            OverlayBlocker.Unregister();
            var cb = instance.onCloseCallback;
            instance.onCloseCallback = null;
            cb?.Invoke();
        }

        // ---------- lifecycle ----------

        private static void EnsureInstance()
        {
            if (instance != null && instance.canvas != null) return;
            if (instance != null) Destroy(instance.gameObject);
            var go = new GameObject("__SettingsOverlay");
            instance = go.AddComponent<SettingsOverlay>();
            instance.Build();
            instance.canvas.gameObject.SetActive(false);
        }

        private void OnDestroy()
        {
            if (instance == this && canvas != null && canvas.gameObject.activeSelf)
                OverlayBlocker.Unregister();
        }

        private void Update()
        {
            if (canvas == null || !canvas.gameObject.activeSelf) return;
            UpdateSelectionHighlight();
            UpdateMicTestBar();

            // Auto-restaurar seleccion si el mouse la perdio y el usuario navega con gamepad/teclado
            if (EventSystem.current != null && EventSystem.current.currentSelectedGameObject == null)
            {
                var kbAuto = Keyboard.current;
                var gpAuto = Gamepad.current;
                bool nav = (gpAuto != null && (
                    gpAuto.dpad.up.wasPressedThisFrame || gpAuto.dpad.down.wasPressedThisFrame ||
                    gpAuto.dpad.left.wasPressedThisFrame || gpAuto.dpad.right.wasPressedThisFrame ||
                    gpAuto.leftStick.up.wasPressedThisFrame || gpAuto.leftStick.down.wasPressedThisFrame ||
                    gpAuto.buttonSouth.wasPressedThisFrame))
                    || (kbAuto != null && (
                    kbAuto.upArrowKey.wasPressedThisFrame || kbAuto.downArrowKey.wasPressedThisFrame ||
                    kbAuto.tabKey.wasPressedThisFrame));
                if (nav && tabs.Count > 0)
                {
                    // Buscar la tab activa o caer en la primera
                    GameObject target = null;
                    foreach (var t in tabs)
                    {
                        if (t.tab == currentTab && t.button != null) { target = t.button.gameObject; break; }
                    }
                    if (target == null && tabs[0].button != null) target = tabs[0].button.gameObject;
                    if (target != null) EventSystem.current.SetSelectedGameObject(target);
                }
            }

            if (consumeInputThisFrame) { consumeInputThisFrame = false; return; }
            // No cerrar con ESC mientras editas el nombre del perfil
            if (perfilEditing) return;

            var kb = Keyboard.current;
            var gp = Gamepad.current;
            bool dismiss = (kb != null && kb.escapeKey.wasPressedThisFrame)
                        || (gp != null && gp.buttonEast.wasPressedThisFrame);
            if (dismiss) Close();
        }

        // ---------- selection highlight + descripcion ----------

        private void UpdateSelectionHighlight()
        {
            var selected = EventSystem.current?.currentSelectedGameObject;
            float lerp = Time.unscaledDeltaTime * 12f;

            // ----- Tabs: 3 estados (active / hover / inactive) -----
            for (int i = 0; i < tabs.Count; i++)
            {
                var tb = tabs[i];
                bool isActive = tb.tab == currentTab;
                bool isHover = !isActive && selected != null && tb.button != null && selected == tb.button.gameObject;

                Color targetCircle = isActive ? tabCircleActiveColor : (isHover ? tabCircleHoverColor : tabCircleInactiveColor);
                Color targetIcon = isActive ? tabIconActiveColor : (isHover ? tabIconHoverColor : tabIconInactiveColor);
                Color targetLabel = isActive ? tabLabelActiveColor : (isHover ? tabLabelHoverColor : tabLabelInactiveColor);

                if (tb.circleBg != null) tb.circleBg.color = Color.Lerp(tb.circleBg.color, targetCircle, lerp);
                if (tb.iconText != null) tb.iconText.color = Color.Lerp(tb.iconText.color, targetIcon, lerp);
                if (tb.labelText != null) tb.labelText.color = Color.Lerp(tb.labelText.color, targetLabel, lerp);

                if (tb.underline != null && tb.underline.gameObject.activeSelf != isActive)
                    tb.underline.gameObject.SetActive(isActive);
            }

            // ----- Rows -----
            string activeDesc = "";
            for (int i = 0; i < rows.Count; i++)
            {
                var row = rows[i];
                bool isSel = selected != null && row.control != null && selected == row.control.gameObject;

                if (row.bg != null)
                {
                    Color target = isSel ? rowSelectedColor : new Color(rowSelectedColor.r, rowSelectedColor.g, rowSelectedColor.b, 0f);
                    row.bg.color = Color.Lerp(row.bg.color, target, lerp);
                }

                if (row.label != null)
                    row.label.color = isSel ? SELECTED_LABEL_COLOR : labelColor;
                if (row.valueLabel != null)
                    row.valueLabel.color = isSel ? SELECTED_LABEL_COLOR : textColor;

                if (isSel) activeDesc = row.description ?? "";
            }

            if (descriptionText != null)
                descriptionText.text = activeDesc;
        }

        // ---------- mic test ----------

        private void UpdateMicTestBar()
        {
            if (!micTestActive || micLevelBarFillRT == null || BreathingInputProvider.Instance == null) return;
            float rms = BreathingInputProvider.Instance.CurrentRms;
            float t = Mathf.Clamp01(rms / 0.04f);
            micLevelBarFillRT.sizeDelta = new Vector2(micLevelBarBaseWidth * t, micLevelBarFillRT.sizeDelta.y);
            if (micTestStatusText != null)
                micTestStatusText.text = $"Probando... RMS: {rms:F4}   (habla / sopla al mic)";
        }

        private void StartMicTest()
        {
            var prov = BreathingInputProvider.Instance;
            if (prov == null)
            {
                if (micTestStatusText != null)
                    micTestStatusText.text = "No hay BreathingInputProvider en esta escena. Solo funciona desde el juego.";
                return;
            }
            if (!prov.MicAvailable)
            {
                if (micTestStatusText != null)
                    micTestStatusText.text = "Windows no detecta ningun microfono.";
                return;
            }
            if (!prov.TryStartMic())
            {
                if (micTestStatusText != null)
                    micTestStatusText.text = "No pude abrir el microfono. Cerra otras apps que lo usen.";
                return;
            }
            micTestActive = true;
            if (micTestButton != null)
            {
                var t = micTestButton.GetComponentInChildren<Text>();
                if (t != null) t.text = "Detener prueba";
            }
        }

        private void StopMicTest()
        {
            if (!micTestActive) return;
            micTestActive = false;
            if (BreathingInputProvider.Instance != null)
                BreathingInputProvider.Instance.StopMic();
            if (micLevelBarFillRT != null)
                micLevelBarFillRT.sizeDelta = new Vector2(0f, micLevelBarFillRT.sizeDelta.y);
            if (micTestStatusText != null)
                micTestStatusText.text = "";
            if (micTestButton != null)
            {
                var t = micTestButton.GetComponentInChildren<Text>();
                if (t != null) t.text = "Probar microfono";
            }
        }

        private void ToggleMicTest()
        {
            if (micTestActive) StopMicTest();
            else StartMicTest();
        }

        // ---------- stagger ----------

        private IEnumerator AnimateRowsIn()
        {
            for (int i = 0; i < rows.Count; i++)
            {
                var rt = rows[i].rowGo.GetComponent<RectTransform>();
                if (rt == null) continue;
                rt.localScale = new Vector3(0.95f, 0.95f, 1f);
                var canvasGroup = rows[i].rowGo.GetComponent<CanvasGroup>();
                if (canvasGroup != null) canvasGroup.alpha = 0f;
            }
            for (int i = 0; i < rows.Count; i++)
            {
                yield return new WaitForSecondsRealtime(rowStaggerDelay);
                var rt = rows[i].rowGo.GetComponent<RectTransform>();
                var canvasGroup = rows[i].rowGo.GetComponent<CanvasGroup>();
                float t = 0f;
                while (t < 0.25f)
                {
                    t += Time.unscaledDeltaTime;
                    float p = Mathf.Clamp01(t / 0.25f);
                    if (rt != null) rt.localScale = Vector3.Lerp(new Vector3(0.95f, 0.95f, 1f), Vector3.one, p);
                    if (canvasGroup != null) canvasGroup.alpha = p;
                    yield return null;
                }
                if (rt != null) rt.localScale = Vector3.one;
                if (canvasGroup != null) canvasGroup.alpha = 1f;
            }
        }

        // ---------- handlers ----------

        private void LoadValuesIntoUI()
        {
            volumeSlider.SetValueWithoutNotify(Settings.MasterVolume);
            musicSlider.SetValueWithoutNotify(Settings.MusicVolume);
            sfxSlider.SetValueWithoutNotify(Settings.SfxVolume);
            cinematicSlider.SetValueWithoutNotify(Settings.CinematicVolume);
            voiceSlider.SetValueWithoutNotify(Settings.VoiceVolume);
            mouseSlider.SetValueWithoutNotify(Settings.MouseSensitivity);
            gamepadSlider.SetValueWithoutNotify(Settings.GamepadSensitivity);
            brightnessSlider.SetValueWithoutNotify(Settings.Brightness);
            calidadSlider.SetValueWithoutNotify(Settings.Calidad);
            invertYToggle.SetIsOnWithoutNotify(Settings.InvertY);
            UpdateSwitchVisual(invertYToggle, invertYBgImg, invertYIndRT);
            pantallaToggle.SetIsOnWithoutNotify(Settings.PantallaCompleta);
            UpdateSwitchVisual(pantallaToggle, pantallaBgImg, pantallaIndRT);
            UpdateValueLabels();
        }

        private void UpdateValueLabels()
        {
            volumeValueText.text = Mathf.RoundToInt(Settings.MasterVolume * 100f) + "%";
            musicValueText.text = Mathf.RoundToInt(Settings.MusicVolume * 100f) + "%";
            sfxValueText.text = Mathf.RoundToInt(Settings.SfxVolume * 100f) + "%";
            cinematicValueText.text = Mathf.RoundToInt(Settings.CinematicVolume * 100f) + "%";
            voiceValueText.text = Mathf.RoundToInt(Settings.VoiceVolume * 100f) + "%";
            mouseValueText.text = Settings.MouseSensitivity.ToString("F2");
            gamepadValueText.text = Mathf.RoundToInt(Settings.GamepadSensitivity).ToString();
            brightnessValueText.text = (Settings.Brightness * 100f).ToString("F0") + "%";
            calidadValueText.text = Settings.NombreCalidad(Settings.Calidad);
        }

        private void OnCalidadChanged(float v) { Settings.Calidad = Mathf.RoundToInt(v); UpdateValueLabels(); }

        private void OnVolumeChanged(float v) { Settings.MasterVolume = v; UpdateValueLabels(); }
        private void OnMusicChanged(float v) { Settings.MusicVolume = v; UpdateValueLabels(); }
        private void OnSfxChanged(float v) { Settings.SfxVolume = v; UpdateValueLabels(); }
        private void OnCinematicChanged(float v) { Settings.CinematicVolume = v; UpdateValueLabels(); }
        private void OnVoiceChanged(float v) { Settings.VoiceVolume = v; UpdateValueLabels(); }
        private void OnMouseChanged(float v) { Settings.MouseSensitivity = v; UpdateValueLabels(); ApplyToActivePlayer(); }
        private void OnGamepadChanged(float v) { Settings.GamepadSensitivity = v; UpdateValueLabels(); ApplyToActivePlayer(); }
        private void OnBrightnessChanged(float v) { Settings.Brightness = v; UpdateValueLabels(); }
        private void OnInvertYChanged(bool v) { Settings.InvertY = v; ApplyToActivePlayer(); }
        private void OnPantallaChanged(bool v) { Settings.PantallaCompleta = v; }

        private void OnRecalibrateClicked()
        {
            BreathingInputProvider.ClearStoredCalibration();
            var mc = FindFirstObjectByType<MicCalibration>();
            if (mc == null)
            {
                if (descriptionText != null) descriptionText.text = "Calibracion borrada. Se mostrara al volver al juego.";
                return;
            }
            onCloseCallback = null;
            Close();
            if (PauseMenuHandler.Instance != null && PauseMenuHandler.Instance.IsOpen)
                PauseMenuHandler.Instance.ClosePause();
            mc.RestartCalibration();
        }

        private void OnResetDefaultsClicked()
        {
            Settings.ResetToDefaults();
            LoadValuesIntoUI();
            ApplyToActivePlayer();
        }

        private void ApplyToActivePlayer()
        {
            var pc = FindFirstObjectByType<EstanDentro.Player.PlayerController>();
            if (pc != null) pc.ApplySettings();
        }

    }
}
