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
    public partial class SettingsOverlay
    {
        // ---------- BUILD UI ----------

        private void Build()
        {
            BuildCanvas();
            BuildPanel();
            BuildTabs();
            BuildRows();
            BuildPerfilContent();
            BuildBottomButtons();
            SwitchTab(SettingsTab.Audio);
        }

        private void BuildCanvas()
        {
            var canvasGo = new GameObject("Settings_Canvas", typeof(RectTransform));
            canvasGo.transform.SetParent(transform, false);
            canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 210;

            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            canvasGo.AddComponent<GraphicRaycaster>();

            var bgGo = new GameObject("BG", typeof(RectTransform));
            var bgRT = bgGo.GetComponent<RectTransform>();
            bgRT.SetParent(canvas.transform, false);
            bgRT.anchorMin = Vector2.zero; bgRT.anchorMax = Vector2.one;
            bgRT.offsetMin = Vector2.zero; bgRT.offsetMax = Vector2.zero;
            bgImage = bgGo.AddComponent<Image>();
            bgImage.color = bgColor;
        }

        private void BuildPanel()
        {
            // Panel transparente fullscreen (no caja modal). Solo contenedor para los hijos.
            var panelGo = new GameObject("Panel", typeof(RectTransform));
            panel = panelGo.GetComponent<RectTransform>();
            panel.SetParent(canvas.transform, false);
            panel.anchorMin = Vector2.zero;
            panel.anchorMax = Vector2.one;
            panel.offsetMin = Vector2.zero;
            panel.offsetMax = Vector2.zero;
            // Sin Image background = transparente, se ve el fondo del menu detras

            // Title arriba con sombra para legibilidad
            var titleTxt = MakeText(panel, "Title", "AJUSTES", 64, FontStyle.Bold, titleColor,
                new Vector2(0, titleY), new Vector2(900f, 90f));
            var titleShadow = titleTxt.gameObject.AddComponent<Shadow>();
            titleShadow.effectColor = new Color(0f, 0f, 0f, 0.85f);
            titleShadow.effectDistance = new Vector2(3f, -4f);

            // Linea decorativa fina debajo del titulo
            var lineGo = new GameObject("TitleLine", typeof(RectTransform));
            var lineRT = lineGo.GetComponent<RectTransform>();
            lineRT.SetParent(panel, false);
            lineRT.anchorMin = new Vector2(0.5f, 0.5f);
            lineRT.anchorMax = new Vector2(0.5f, 0.5f);
            lineRT.pivot = new Vector2(0.5f, 0.5f);
            lineRT.sizeDelta = new Vector2(280f, 2f);
            lineRT.anchoredPosition = new Vector2(0, titleY - 60f);
            lineGo.AddComponent<Image>().color = panelBorderColor;

            // Description text abajo del contenido
            descriptionText = MakeText(panel, "Description", "", 18, FontStyle.Italic, descColor,
                new Vector2(0, descriptionY), new Vector2(1000f, 40f));
            var descShadow = descriptionText.gameObject.AddComponent<Shadow>();
            descShadow.effectColor = new Color(0f, 0f, 0f, 0.7f);
            descShadow.effectDistance = new Vector2(1f, -1f);
        }

        private void BuildRows()
        {
            // Cada tab tiene su propia stack vertical empezando desde firstRowY.
            // Se construyen todas en sus posiciones; SwitchTab() activa/desactiva por tab.

            // ===== TAB AUDIO =====
            float yAudio = firstRowY;
            volumeSlider = AddSliderRow(panel, ref yAudio, "Audio general",
                "Volumen general (master) del juego.",
                0f, 1f, OnVolumeChanged, out volumeValueText, SettingsTab.Audio);

            musicSlider = AddSliderRow(panel, ref yAudio, "Musica",
                "Pistas de musica del menu y ambiente musical.",
                0f, 1f, OnMusicChanged, out musicValueText, SettingsTab.Audio);

            cinematicSlider = AddSliderRow(panel, ref yAudio, "Cinematicas",
                "Audio de las cinematicas (intro, flashback, outro).",
                0f, 1f, OnCinematicChanged, out cinematicValueText, SettingsTab.Audio);

            sfxSlider = AddSliderRow(panel, ref yAudio, "Efectos",
                "Sonidos de interaccion (papel, mecanismos, ambient stingers).",
                0f, 1f, OnSfxChanged, out sfxValueText, SettingsTab.Audio);

            voiceSlider = AddSliderRow(panel, ref yAudio, "Voces",
                "Susurros y dialogos en el juego.",
                0f, 1f, OnVoiceChanged, out voiceValueText, SettingsTab.Audio);

            // ===== TAB VIDEO =====
            float yVideo = firstRowY;
            brightnessSlider = AddSliderRow(panel, ref yVideo, "Brillo",
                "Brillo general del juego. Util si tu monitor es muy oscuro.",
                Settings.BRIGHTNESS_MIN, Settings.BRIGHTNESS_MAX, OnBrightnessChanged, out brightnessValueText,
                SettingsTab.Video);

            calidadSlider = AddSliderRow(panel, ref yVideo, "Calidad grafica",
                "Alta: niebla y sombras completas. Media: para tarjetas de 4 GB. Baja: para equipos sencillos.",
                0f, Settings.CalidadMax, OnCalidadChanged, out calidadValueText, SettingsTab.Video);
            calidadSlider.wholeNumbers = true;
            calidadSlider.direction = Slider.Direction.RightToLeft;              // a la derecha = más calidad (nivel 0)

            pantallaToggle = AddToggleRow(panel, ref yVideo, "Pantalla completa",
                "Encendido: el juego ocupa todo el monitor. Apagado: se juega en una ventana.",
                OnPantallaChanged, SettingsTab.Video);
            pantallaBgImg = invertYBgImg; pantallaIndRT = invertYIndRT;          // AddToggleRow deja ahí el último switch creado

            // ===== TAB CONTROLES =====
            float yCtrl = firstRowY;
            mouseSlider = AddSliderRow(panel, ref yCtrl, "Sensibilidad mouse",
                "Velocidad de la camara con el mouse. Subir para girar mas rapido.",
                Settings.MOUSE_SENS_MIN, Settings.MOUSE_SENS_MAX, OnMouseChanged, out mouseValueText,
                SettingsTab.Controles);

            gamepadSlider = AddSliderRow(panel, ref yCtrl, "Sensibilidad mando",
                "Velocidad de la camara con el stick derecho del mando.",
                Settings.GAMEPAD_SENS_MIN, Settings.GAMEPAD_SENS_MAX, OnGamepadChanged, out gamepadValueText,
                SettingsTab.Controles);

            invertYToggle = AddToggleRow(panel, ref yCtrl, "Invertir eje Y",
                "Si esta activado, mover el mouse hacia arriba mira hacia abajo.",
                OnInvertYChanged, SettingsTab.Controles);

            // ===== TAB MIC =====
            float yMic = firstRowY;
            AddMicTestRow(panel, ref yMic,
                "Prueba el microfono. La barra muestra el nivel de audio en tiempo real.",
                SettingsTab.Mic);
            // Boton de re-calibrar dentro del propio tab MIC (antes estaba abajo).
            AddRecalibrateRow(panel, ref yMic, SettingsTab.Mic);
        }

        private void AddRecalibrateRow(Transform parent, ref float y, SettingsTab tab)
        {
            // Una "row" que solo contiene un boton centrado, alineado al estilo de las otras rows.
            var rowGo = new GameObject("Row_Recalibrate", typeof(RectTransform));
            var rt = rowGo.GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(contentWidth, rowHeight - 6f);
            rt.anchoredPosition = new Vector2(0f, y);
            rowGo.AddComponent<CanvasGroup>();
            var rowBg = rowGo.AddComponent<Image>();
            rowBg.color = new Color(rowSelectedColor.r, rowSelectedColor.g, rowSelectedColor.b, 0f);
            rowBg.raycastTarget = false;

            var btn = MakeButton(rowGo.transform, "Btn_Recalibrate", "Re-calibrar microfono",
                Vector2.zero, new Vector2(280f, 40f), OnRecalibrateClicked);

            // Registramos esta row para que SwitchTab la oculte cuando no estes en MIC.
            // No tiene control selectable separado — el btn ES el control.
            rows.Add(new Row {
                rowGo = rowGo,
                bg = rowBg,
                control = btn,
                label = null,
                description = "Vuelve a calibrar el microfono desde cero (ruido ambiental + nivel de exhalacion).",
                tab = tab
            });

            y -= rowHeight;
        }

        private void BuildBottomButtons()
        {
            // ----- Esquina top-right: solo icono de cerrar (Perfil se movio al tab PERFIL) -----
            BuildCornerIconButton("Btn_Close", "✕", new Vector2(-45f, -45f), 60f, () => Close());

            // ----- Bottom-right: botón discreto de "Restaurar defaults" (sin caja) -----
            BuildDiscreteTextButton("Btn_Reset", "restaurar defaults",
                new Vector2(440f, bottomButtonsY), OnResetDefaultsClicked);
        }

        private void BuildCornerIconButton(string name, string iconChar, Vector2 anchoredOffset, float size, System.Action onClick)
        {
            // Anchor top-right del panel; anchoredOffset es relativo a esa esquina (X negativo = entrar al panel).
            var go = new GameObject(name, typeof(RectTransform));
            var rt = go.GetComponent<RectTransform>();
            rt.SetParent(panel, false);
            rt.anchorMin = new Vector2(1f, 1f);
            rt.anchorMax = new Vector2(1f, 1f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(size, size);
            rt.anchoredPosition = anchoredOffset;

            // Caja redonda (mismo estilo que tabs)
            var img = go.AddComponent<Image>();
            img.sprite = CreateCircleSprite(96);
            img.color = tabCircleInactiveColor;
            img.raycastTarget = true;

            var btn = go.AddComponent<Button>();
            var c = btn.colors;
            c.normalColor = Color.white;
            c.highlightedColor = new Color(1.4f, 1.3f, 1.05f, 1f);
            c.pressedColor = new Color(0.85f, 0.7f, 0.28f, 1f);
            c.selectedColor = new Color(1.2f, 1.15f, 0.95f, 1f);
            c.fadeDuration = 0.12f;
            btn.colors = c;
            btn.targetGraphic = img;
            btn.onClick.AddListener(() => onClick?.Invoke());

            // Icono Unicode (font size proporcional al boton)
            var iconGo = new GameObject("Icon", typeof(RectTransform));
            var iconRT = iconGo.GetComponent<RectTransform>();
            iconRT.SetParent(go.transform, false);
            iconRT.anchorMin = Vector2.zero; iconRT.anchorMax = Vector2.one;
            iconRT.offsetMin = Vector2.zero; iconRT.offsetMax = Vector2.zero;
            var iconTxt = iconGo.AddComponent<Text>();
            iconTxt.font = GetDefaultFont();
            iconTxt.text = iconChar;
            iconTxt.alignment = TextAnchor.MiddleCenter;
            iconTxt.fontSize = Mathf.RoundToInt(size * 0.55f);
            iconTxt.fontStyle = FontStyle.Bold;
            iconTxt.color = tabIconHoverColor;
            iconTxt.raycastTarget = false;
        }

        private void BuildDiscreteTextButton(string name, string label, Vector2 anchoredPos, System.Action onClick)
        {
            // Boton sin caja: el padre tiene una Image transparente para raycast,
            // y un Text como hijo (el targetGraphic del Button) que recibe el tint del hover.
            var go = new GameObject(name, typeof(RectTransform));
            var rt = go.GetComponent<RectTransform>();
            rt.SetParent(panel, false);
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(220f, 28f);
            rt.anchoredPosition = anchoredPos;

            var img = go.AddComponent<Image>();
            img.color = new Color(0f, 0f, 0f, 0f);
            img.raycastTarget = true;

            var lblGo = new GameObject("Lbl", typeof(RectTransform));
            var lblRT = lblGo.GetComponent<RectTransform>();
            lblRT.SetParent(go.transform, false);
            lblRT.anchorMin = Vector2.zero; lblRT.anchorMax = Vector2.one;
            lblRT.offsetMin = Vector2.zero; lblRT.offsetMax = Vector2.zero;
            var lblTxt = lblGo.AddComponent<Text>();
            lblTxt.font = GetDefaultFont();
            lblTxt.text = label;
            lblTxt.alignment = TextAnchor.MiddleCenter;
            lblTxt.fontSize = 14;
            lblTxt.fontStyle = FontStyle.Italic;
            // Color base del texto: tinte cremoso semi-transparente.
            lblTxt.color = new Color(labelColor.r, labelColor.g, labelColor.b, 0.55f);
            lblTxt.raycastTarget = false;

            var btn = go.AddComponent<Button>();
            // El targetGraphic es el Text para que el tint del hover aplique al texto.
            btn.targetGraphic = lblTxt;
            var c = btn.colors;
            c.normalColor = Color.white; // multiplier 1: deja el color base tal cual
            c.highlightedColor = new Color(1.5f, 1.5f, 1.5f, 1.8f); // texto mas brillante
            c.pressedColor = new Color(0.9f, 0.7f, 0.3f, 1.8f);
            c.selectedColor = new Color(1.5f, 1.5f, 1.5f, 1.8f);
            c.fadeDuration = 0.12f;
            btn.colors = c;
            btn.onClick.AddListener(() => onClick?.Invoke());
        }

        // ---------- tabs ----------

        private void BuildTabs()
        {
            // 5 tabs centrados con icono Unicode arriba y label abajo.
            // Total ancho = 5 * tabWidth + 4 * tabSpacing.
            const int N = 5;
            float total = N * tabWidth + (N - 1) * tabSpacing;
            float step = tabWidth + tabSpacing;
            float startX = -total * 0.5f + tabWidth * 0.5f;

            BuildTab(0, startX,             "♪", "AUDIO",     SettingsTab.Audio);
            BuildTab(1, startX + step,      "☀", "GRÁFICOS",  SettingsTab.Video);
            BuildTab(2, startX + 2f * step, "◆", "CONTROLES", SettingsTab.Controles);
            BuildTab(3, startX + 3f * step, "◉", "MIC",       SettingsTab.Mic);
            BuildTab(4, startX + 4f * step, "☺", "PERFIL",    SettingsTab.Perfil);
        }

        private void BuildTab(int index, float xCenter, string iconChar, string labelText, SettingsTab tab,
            System.Action customOnClick = null)
        {
            var go = new GameObject("Tab_" + tab.ToString(), typeof(RectTransform));
            var rt = go.GetComponent<RectTransform>();
            rt.SetParent(panel, false);
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(tabWidth, tabHeight);
            rt.anchoredPosition = new Vector2(xCenter, tabsY);

            // Boton transparente que cubre todo el tab (clickeable)
            var img = go.AddComponent<Image>();
            img.color = new Color(0f, 0f, 0f, 0f);
            img.raycastTarget = true;

            var btn = go.AddComponent<Button>();
            // El boton no usa color transitions — el hover lo manejamos manualmente en
            // UpdateSelectionHighlight para coordinarlo con el estado activo del tab.
            var btnColors = btn.colors;
            btnColors.normalColor = Color.white;
            btnColors.highlightedColor = Color.white;
            btnColors.pressedColor = Color.white;
            btnColors.selectedColor = Color.white;
            btnColors.fadeDuration = 0f;
            btn.colors = btnColors;
            btn.transition = Selectable.Transition.None;
            var capturedTab = tab;
            var capturedOnClick = customOnClick;
            btn.onClick.AddListener(() => {
                MainMenuController.PlaySharedUIClick();
                if (capturedOnClick != null) capturedOnClick();
                else SwitchTab(capturedTab);
            });

            // Caja redonda detras del icono
            var circleGo = new GameObject("IconBg", typeof(RectTransform));
            var circleRT = circleGo.GetComponent<RectTransform>();
            circleRT.SetParent(go.transform, false);
            circleRT.anchorMin = new Vector2(0.5f, 0.5f);
            circleRT.anchorMax = new Vector2(0.5f, 0.5f);
            circleRT.pivot = new Vector2(0.5f, 0.5f);
            circleRT.sizeDelta = new Vector2(tabCircleSize, tabCircleSize);
            circleRT.anchoredPosition = new Vector2(0f, 18f);
            var circleImg = circleGo.AddComponent<Image>();
            circleImg.sprite = CreateCircleSprite(96);
            circleImg.color = tabCircleInactiveColor;
            circleImg.raycastTarget = false;

            // Icono Unicode encima del circulo
            var iconGo = new GameObject("Icon", typeof(RectTransform));
            var iconRT = iconGo.GetComponent<RectTransform>();
            iconRT.SetParent(go.transform, false);
            iconRT.anchorMin = new Vector2(0.5f, 0.5f);
            iconRT.anchorMax = new Vector2(0.5f, 0.5f);
            iconRT.pivot = new Vector2(0.5f, 0.5f);
            iconRT.sizeDelta = new Vector2(tabCircleSize, tabCircleSize);
            iconRT.anchoredPosition = new Vector2(0f, 18f);
            var iconTxt = iconGo.AddComponent<Text>();
            iconTxt.font = GetDefaultFont();
            iconTxt.text = iconChar;
            iconTxt.alignment = TextAnchor.MiddleCenter;
            iconTxt.fontSize = 28;
            iconTxt.fontStyle = FontStyle.Normal;
            iconTxt.color = tabIconInactiveColor;
            iconTxt.raycastTarget = false;

            // Label debajo del circulo
            var lblGo = new GameObject("Lbl", typeof(RectTransform));
            var lblRT = lblGo.GetComponent<RectTransform>();
            lblRT.SetParent(go.transform, false);
            lblRT.anchorMin = new Vector2(0.5f, 0.5f);
            lblRT.anchorMax = new Vector2(0.5f, 0.5f);
            lblRT.pivot = new Vector2(0.5f, 0.5f);
            lblRT.sizeDelta = new Vector2(tabWidth, 22f);
            lblRT.anchoredPosition = new Vector2(0f, -28f);
            var lblTxt = lblGo.AddComponent<Text>();
            lblTxt.font = GetDefaultFont();
            lblTxt.text = labelText;
            lblTxt.alignment = TextAnchor.MiddleCenter;
            lblTxt.fontSize = 14;
            lblTxt.fontStyle = FontStyle.Bold;
            lblTxt.color = tabLabelInactiveColor;
            lblTxt.raycastTarget = false;

            // Underline (debajo del tab) — visible solo en tab activo
            var underGo = new GameObject("Underline", typeof(RectTransform));
            var underRT = underGo.GetComponent<RectTransform>();
            underRT.SetParent(go.transform, false);
            underRT.anchorMin = new Vector2(0.5f, 0.5f);
            underRT.anchorMax = new Vector2(0.5f, 0.5f);
            underRT.pivot = new Vector2(0.5f, 0.5f);
            underRT.sizeDelta = new Vector2(tabCircleSize + 8f, 2f);
            underRT.anchoredPosition = new Vector2(0f, -tabHeight * 0.5f + 2f);
            underGo.AddComponent<Image>().color = tabUnderlineColor;
            underGo.SetActive(false);

            tabs.Add(new TabButton {
                tab = tab,
                button = btn,
                circleBg = circleImg,
                iconText = iconTxt,
                labelText = lblTxt,
                underline = underRT
            });
        }

        private Sprite CreateCircleSprite(int size)
        {
            // Circulo lleno con borde suave (antialias por alpha en el borde).
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            tex.wrapMode = TextureWrapMode.Clamp;
            var px = new Color[size * size];
            float cx = size * 0.5f, cy = size * 0.5f;
            float r = size * 0.5f - 1f;
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float dx = x - cx, dy = y - cy;
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                float a = Mathf.Clamp01(r - d);
                px[y * size + x] = new Color(1f, 1f, 1f, a);
            }
            tex.SetPixels(px);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
        }

        private Sprite roundedRectSpriteCache;

        private Sprite GetRoundedRectSprite()
        {
            // Sprite 9-sliced con esquinas redondeadas parcialmente. Cacheado para reusar.
            if (roundedRectSpriteCache != null) return roundedRectSpriteCache;

            // Textura cuadrada chica (32x32). Las esquinas tienen radius=8px (parcial).
            const int size = 32;
            const int radius = 8;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            tex.wrapMode = TextureWrapMode.Clamp;
            var px = new Color[size * size];
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                // Distancia a la esquina mas cercana
                float dx = x < radius ? (radius - x) : (x >= size - radius ? x - (size - radius - 1) : 0);
                float dy = y < radius ? (radius - y) : (y >= size - radius ? y - (size - radius - 1) : 0);
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                float a = d > 0f ? Mathf.Clamp01(radius - d) : 1f;
                px[y * size + x] = new Color(1f, 1f, 1f, a);
            }
            tex.SetPixels(px);
            tex.Apply();
            // Border 9-slice: las esquinas se mantienen al tamaño del radius, el centro se estira.
            var spr = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f),
                100f, 0u, SpriteMeshType.FullRect, new Vector4(radius, radius, radius, radius));
            roundedRectSpriteCache = spr;
            return spr;
        }

        private void ApplyRounded(Image img)
        {
            // Helper para aplicar el sprite redondeado y configurar Image como Sliced.
            if (img == null) return;
            img.sprite = GetRoundedRectSprite();
            img.type = Image.Type.Sliced;
        }

        private void SwitchTab(SettingsTab newTab)
        {
            currentTab = newTab;

            // Activar/desactivar filas segun tab. Perfil es especial: no tiene rows
            // (su contenido es perfilContent que se activa aparte).
            Selectable firstOfTab = null;
            for (int i = 0; i < rows.Count; i++)
            {
                bool show = rows[i].tab == newTab;
                if (rows[i].rowGo != null) rows[i].rowGo.SetActive(show);
                if (show && firstOfTab == null) firstOfTab = rows[i].control;
            }

            // Activar/desactivar el contenido embebido del Perfil
            if (perfilContent != null)
                perfilContent.SetActive(newTab == SettingsTab.Perfil);

            if (newTab == SettingsTab.Perfil)
            {
                // Cargar datos cada vez que entras al tab (refresca info de cuenta y partidas)
                ResetPerfilUiState();
                LoadPerfilDataFromApi();
                if (perfilEditButton != null)
                    EventSystem.current?.SetSelectedGameObject(perfilEditButton.gameObject);
            }
            else if (firstOfTab != null)
            {
                EventSystem.current?.SetSelectedGameObject(firstOfTab.gameObject);
            }

            // El visual de los tabs (circle bg, icon color, label color, underline)
            // se actualiza cada frame en UpdateSelectionHighlight con Lerp.
        }

    }
}
