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
    public partial class MainMenuController
    {
        // ---------- build ----------

        private void EnsureEventSystem()
        {
            var existing = FindFirstObjectByType<EventSystem>();
            if (existing != null) return;
            var go = new GameObject("EventSystem");
            go.AddComponent<EventSystem>();
            go.AddComponent<InputSystemUIInputModule>();
        }

        private void BuildUI()
        {
            var canvasGo = new GameObject("MainMenu_Canvas");
            canvasGo.transform.SetParent(transform, false);
            canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 0;

            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            canvasGo.AddComponent<GraphicRaycaster>();

            canvasGroup = canvasGo.AddComponent<CanvasGroup>();
            canvasGroup.alpha = 0f;

            // Fondo base: gradiente vertical SIEMPRE (por si la imagen no cubre o tiene transparencia)
            var bgGo = new GameObject("BG_Gradient");
            bgGo.transform.SetParent(canvas.transform, false);
            var bgRT = bgGo.AddComponent<RectTransform>();
            bgRT.anchorMin = Vector2.zero;
            bgRT.anchorMax = Vector2.one;
            bgRT.offsetMin = Vector2.zero;
            bgRT.offsetMax = Vector2.zero;
            var bgImg = bgGo.AddComponent<Image>();
            bgImg.sprite = MakeVerticalGradientSprite(256, backgroundTopColor, backgroundBottomColor);
            bgImg.raycastTarget = false;

            // Imagen de fondo (si esta asignada): se renderiza encima del gradiente con paneo Ken Burns
            if (backgroundImage != null)
            {
                // Crear con RectTransform desde el principio para evitar el bug de
                // Transform reemplazado que rompe la jerarquia.
                var bgImgGo = new GameObject("BG_Image", typeof(RectTransform));
                backgroundImageRT = bgImgGo.GetComponent<RectTransform>();
                backgroundImageRT.SetParent(canvas.transform, false);
                backgroundImageRT.anchorMin = Vector2.zero;
                backgroundImageRT.anchorMax = Vector2.one;
                backgroundImageRT.offsetMin = Vector2.zero;
                backgroundImageRT.offsetMax = Vector2.zero;
                var bImg = bgImgGo.AddComponent<Image>();
                bImg.sprite = backgroundImage;
                bImg.color = backgroundImageTint;
                bImg.preserveAspect = false;
                bImg.raycastTarget = false;
                backgroundImageRT.SetSiblingIndex(1);
            }

            // Capa de color encima de la imagen (oscurece para que el texto se lea)
            // Usa el slider 'backgroundOverlayAlpha' como override del alpha del color.
            if (backgroundOverlayAlpha > 0.001f)
            {
                var ovGo = new GameObject("BG_Overlay");
                ovGo.transform.SetParent(canvas.transform, false);
                var ovRT = ovGo.AddComponent<RectTransform>();
                ovRT.anchorMin = Vector2.zero;
                ovRT.anchorMax = Vector2.one;
                ovRT.offsetMin = Vector2.zero;
                ovRT.offsetMax = Vector2.zero;
                var ovImg = ovGo.AddComponent<Image>();
                var ovColor = backgroundOverlayColor;
                ovColor.a = backgroundOverlayAlpha;
                ovImg.color = ovColor;
                ovImg.raycastTarget = false;
            }

            // Vignette con tinte rojizo (sangre seca)
            BuildVignette(canvas.transform);

            // Noise grain sutil sobre todo
            BuildNoiseLayer(canvas.transform);

            // Intense Glitch: pre-crear N bandas horizontales, ocultas por defecto
            if (intenseGlitchEnabled && glitchBandCount > 0)
            {
                glitchBandGOs = new GameObject[glitchBandCount];
                glitchBandImgs = new Image[glitchBandCount];
                glitchBandRTs = new RectTransform[glitchBandCount];
                for (int i = 0; i < glitchBandCount; i++)
                {
                    var go = new GameObject($"GlitchBand_{i}", typeof(RectTransform));
                    var rt = go.GetComponent<RectTransform>();
                    rt.SetParent(canvas.transform, false);
                    rt.anchorMin = new Vector2(0f, 0.5f);
                    rt.anchorMax = new Vector2(1f, 0.5f);
                    rt.pivot = new Vector2(0.5f, 0.5f);
                    rt.sizeDelta = new Vector2(0f, 30f);
                    rt.anchoredPosition = Vector2.zero;
                    var img = go.AddComponent<Image>();
                    img.color = Color.clear;
                    img.raycastTarget = false;
                    go.SetActive(false);
                    glitchBandGOs[i] = go;
                    glitchBandImgs[i] = img;
                    glitchBandRTs[i] = rt;
                }
            }

            // === LAYOUT CINEMATOGRAFICO CENTRADO ===
            // MenuPanel agrupa el UI del menu (titulo, botones, etc) bajo un CanvasGroup
            // para poder ocultarlos al abrir Ajustes sin perder el fondo.
            var menuPanelGo = new GameObject("MenuPanel", typeof(RectTransform));
            var menuPanelRT = menuPanelGo.GetComponent<RectTransform>();
            menuPanelRT.SetParent(canvas.transform, false);
            menuPanelRT.anchorMin = Vector2.zero;
            menuPanelRT.anchorMax = Vector2.one;
            menuPanelRT.offsetMin = Vector2.zero;
            menuPanelRT.offsetMax = Vector2.zero;
            menuPanelGroup = menuPanelGo.AddComponent<CanvasGroup>();
            menuPanelTransform = menuPanelGo.transform;

            // Origen: centro del canvas. Todos los elementos se anclan en (0.5, 0.5).
            // Title arriba del centro, subtitle pegado abajo, botones en columna, footer al pie.
            titleText = MakeMenuText("Title", gameTitle, 110, FontStyle.Bold, titleColor,
                new Vector2(0f, 220f), new Vector2(1400, 160), useTitleFont: true);
            titleRT = titleText.GetComponent<RectTransform>();
            titleAnchoredOriginalPos = titleRT.anchoredPosition;

            // Subtitle - pegado debajo del titulo
            MakeMenuText("Subtitle", "— " + gameSubtitle + " —", 28, FontStyle.Italic, subtitleColor,
                new Vector2(0f, 120f), new Vector2(900, 44), useTitleFont: false);

            // Botones en columna centrada, debajo del subtitle.
            playButton = MakeMenuButton("Btn_Play", "NUEVA PARTIDA", Vector2.zero, OnPlayClicked);
            explorarButton = MakeMenuButton("Btn_Explorar", "EXPLORAR EL COLEGIO", Vector2.zero, OnExplorarClicked);
            continueButton = MakeMenuButton("Btn_Continue", "CONTINUAR", Vector2.zero, OnContinueClicked);
            settingsButton = MakeMenuButton("Btn_Settings", "AJUSTES", Vector2.zero, OnSettingsClicked);
            quitButton = MakeMenuButton("Btn_Quit", "SALIR", Vector2.zero, OnQuitClicked);

            buttonRTs = new RectTransform[] {
                playButton.GetComponent<RectTransform>(),
                explorarButton.GetComponent<RectTransform>(),
                continueButton.GetComponent<RectTransform>(),
                settingsButton.GetComponent<RectTransform>(),
                quitButton.GetComponent<RectTransform>()
            };

            SetupNavigation(playButton, explorarButton, continueButton, settingsButton, quitButton);
            RelayoutButtons();

            // Hint pequeño debajo del boton Continuar para indicar estado (sin partidas / sin conexion).
            continueHintText = MakeMenuText("ContinueHint", "", 12, FontStyle.Italic,
                new Color(bodyColor.r, bodyColor.g, bodyColor.b, 0.6f),
                Vector2.zero, new Vector2(buttonWidth, 14f), useTitleFont: false);
            var continueRT = continueButton.GetComponent<RectTransform>();
            var hintRT = continueHintText.GetComponent<RectTransform>();
            hintRT.anchoredPosition = new Vector2(continueRT.anchoredPosition.x,
                continueRT.anchoredPosition.y - (buttonHeight * 0.5f) - 7f);
            continueHintText.gameObject.SetActive(false);

            // Footer / version - centrado al pie del canvas
            MakeMenuText("Footer", versionLabel, 14, FontStyle.Normal,
                new Color(bodyColor.r, bodyColor.g, bodyColor.b, 0.45f),
                new Vector2(0f, -460f), new Vector2(800, 28), useTitleFont: false);

            ConstruirEleccion();
        }

        private void BuildVignette(Transform parent)
        {
            if (vignetteAlpha <= 0.001f) return;
            var vGo = new GameObject("Vignette");
            vGo.transform.SetParent(parent, false);
            var rt = vGo.AddComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            var img = vGo.AddComponent<Image>();
            var vColor = vignetteColor;
            vColor.a = vignetteAlpha;
            img.sprite = MakeRadialVignetteSprite(256, vColor);
            img.raycastTarget = false;
        }

        private Sprite MakeVerticalGradientSprite(int height, Color top, Color bottom)
        {
            var tex = new Texture2D(2, height, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            tex.wrapMode = TextureWrapMode.Clamp;
            var px = new Color[2 * height];
            for (int y = 0; y < height; y++)
            {
                float t = (float)y / (height - 1);
                Color c = Color.Lerp(bottom, top, t);
                px[y * 2] = c;
                px[y * 2 + 1] = c;
            }
            tex.SetPixels(px);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, 2, height), new Vector2(0.5f, 0.5f));
        }

        private void BuildNoiseLayer(Transform parent)
        {
            if (!noiseEnabled) return;
            var go = new GameObject("Noise", typeof(RectTransform));
            var rt = go.GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            var img = go.AddComponent<Image>();
            img.sprite = MakeNoiseSprite(512);
            img.color = new Color(1f, 1f, 1f, noiseAlpha);
            img.raycastTarget = false;
        }

        private Sprite MakeNoiseSprite(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Point;
            tex.wrapMode = TextureWrapMode.Repeat;
            var px = new Color[size * size];
            for (int i = 0; i < px.Length; i++)
            {
                float v = Random.value;
                px[i] = new Color(v, v, v, v);
            }
            tex.SetPixels(px);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
        }

        private Sprite MakeRadialVignetteSprite(int size, Color edge)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            tex.wrapMode = TextureWrapMode.Clamp;
            var px = new Color[size * size];
            float cx = size * 0.5f, cy = size * 0.5f;
            float r = size * 0.5f;
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float dx = (x - cx) / r;
                float dy = (y - cy) / r;
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                // Curva mas pronunciada: 0 hasta 0.3, despues sube fuerte
                float t = Mathf.Clamp01((d - 0.3f) / 0.7f);
                t = t * t; // ease in cuadratico
                px[y * size + x] = new Color(edge.r, edge.g, edge.b, edge.a * t);
            }
            tex.SetPixels(px);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
        }

        private Button MakeMenuButton(string name, string label, Vector2 anchoredPos, System.Action onClick)
        {
            var go = new GameObject(name, typeof(RectTransform));
            var rt = go.GetComponent<RectTransform>();
            rt.SetParent(menuPanelTransform != null ? menuPanelTransform : canvas.transform, false);
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(buttonWidth, buttonHeight);
            rt.anchoredPosition = anchoredPos;

            var img = go.AddComponent<Image>();
            img.color = buttonNormalColor;
            img.raycastTarget = true;

            var btn = go.AddComponent<Button>();
            var colors = btn.colors;
            colors.normalColor = buttonNormalColor;
            colors.highlightedColor = buttonHoverColor;
            colors.pressedColor = buttonPressedColor;
            colors.selectedColor = buttonHoverColor;
            colors.disabledColor = new Color(0.2f, 0.2f, 0.2f, 0.4f);
            colors.fadeDuration = 0.12f;
            btn.colors = colors;
            btn.onClick.AddListener(() => { PlayUiClip(uiClickClip, uiClickVolume); onClick?.Invoke(); });

            // Hover via EventTrigger
            var trigger = go.AddComponent<EventTrigger>();
            var hoverEntry = new EventTrigger.Entry { eventID = EventTriggerType.PointerEnter };
            hoverEntry.callback.AddListener(_ => PlayUiClip(uiHoverClip, uiHoverVolume));
            trigger.triggers.Add(hoverEntry);

            var outline = go.AddComponent<Outline>();
            outline.effectColor = new Color(buttonHoverColor.r, buttonHoverColor.g, buttonHoverColor.b, 0.4f);
            outline.effectDistance = new Vector2(2f, -2f);

            // Label
            var lblGo = new GameObject("Label", typeof(RectTransform));
            var lblRT = lblGo.GetComponent<RectTransform>();
            lblRT.SetParent(go.transform, false);
            lblRT.anchorMin = Vector2.zero;
            lblRT.anchorMax = Vector2.one;
            lblRT.offsetMin = new Vector2(20f, 0f);
            lblRT.offsetMax = new Vector2(-20f, 0f);
            var lblTxt = lblGo.AddComponent<Text>();
            lblTxt.font = GetBodyFont();
            lblTxt.text = label;
            lblTxt.alignment = TextAnchor.MiddleCenter;
            lblTxt.fontSize = 28;
            lblTxt.fontStyle = FontStyle.Bold;
            lblTxt.color = buttonTextColor;
            lblTxt.raycastTarget = false;

            return btn;
        }

        private Text MakeMenuText(string name, string content, int size, FontStyle style, Color color,
            Vector2 anchoredPos, Vector2 sizeDelta, bool useTitleFont)
        {
            var go = new GameObject(name, typeof(RectTransform));
            var rt = go.GetComponent<RectTransform>();
            rt.SetParent(menuPanelTransform != null ? menuPanelTransform : canvas.transform, false);
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = sizeDelta;
            rt.anchoredPosition = anchoredPos;
            var t = go.AddComponent<Text>();
            t.font = useTitleFont ? GetTitleFont() : GetBodyFont();
            t.text = content;
            t.alignment = TextAnchor.MiddleCenter;
            t.fontSize = size;
            t.fontStyle = style;
            t.color = color;
            t.raycastTarget = false;

            if (useTitleFont)
            {
                var shadow = go.AddComponent<Shadow>();
                shadow.effectColor = new Color(0f, 0f, 0f, 0.7f);
                shadow.effectDistance = new Vector2(3f, -4f);
            }

            return t;
        }

        private void SetupNavigation(params Button[] btns)
        {
            int n = btns.Length;
            for (int i = 0; i < n; i++)
            {
                SetVerticalNav(btns[i],
                    prev: btns[(i - 1 + n) % n],
                    next: btns[(i + 1) % n]);
            }
        }

        private void SetVerticalNav(Button btn, Button prev, Button next)
        {
            var nav = btn.navigation;
            nav.mode = Navigation.Mode.Explicit;
            nav.selectOnUp = prev;
            nav.selectOnDown = next;
            btn.navigation = nav;
        }

        private Font GetTitleFont()
        {
            if (titleFont != null) return titleFont;
            return GetDefaultFont();
        }

        private Font GetBodyFont()
        {
            if (bodyFont != null) return bodyFont;
            return GetDefaultFont();
        }

        private static Font GetDefaultFont()
        {
            Font f = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (f == null) f = Resources.GetBuiltinResource<Font>("Arial.ttf");
            return f;
        }
    }
}
