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
        // ---------- helpers de filas ----------

        private Slider AddSliderRow(Transform parent, ref float y, string labelText, string description,
            float min, float max, System.Action<float> onChanged, out Text valueText, SettingsTab tab)
        {
            var row = MakeRow(parent, y, labelText, description, tab, out var rowGo, out var rowBg, out var labelTxt);

            // Slider
            var sliderGo = new GameObject("Slider", typeof(RectTransform));
            var sliderRT = sliderGo.GetComponent<RectTransform>();
            sliderRT.SetParent(rowGo.transform, false);
            sliderRT.anchorMin = new Vector2(0.5f, 0.5f);
            sliderRT.anchorMax = new Vector2(0.5f, 0.5f);
            sliderRT.pivot = new Vector2(0.5f, 0.5f);
            sliderRT.sizeDelta = new Vector2(controlColWidth - 20f, 22f);
            sliderRT.anchoredPosition = new Vector2(60f, 0f);

            var sBgGo = new GameObject("Bg", typeof(RectTransform));
            var sBgRT = sBgGo.GetComponent<RectTransform>();
            sBgRT.SetParent(sliderRT, false);
            sBgRT.anchorMin = Vector2.zero; sBgRT.anchorMax = Vector2.one;
            sBgRT.offsetMin = Vector2.zero; sBgRT.offsetMax = Vector2.zero;
            var sBgImg = sBgGo.AddComponent<Image>();
            sBgImg.color = sliderBgColor;
            ApplyRounded(sBgImg);

            var fillAreaGo = new GameObject("Fill Area", typeof(RectTransform));
            var fillAreaRT = fillAreaGo.GetComponent<RectTransform>();
            fillAreaRT.SetParent(sliderRT, false);
            fillAreaRT.anchorMin = new Vector2(0f, 0f);
            fillAreaRT.anchorMax = new Vector2(1f, 1f);
            fillAreaRT.offsetMin = new Vector2(4f, 4f);
            fillAreaRT.offsetMax = new Vector2(-4f, -4f);

            var fillGo = new GameObject("Fill", typeof(RectTransform));
            var fillRT = fillGo.GetComponent<RectTransform>();
            fillRT.SetParent(fillAreaRT, false);
            fillRT.anchorMin = Vector2.zero; fillRT.anchorMax = Vector2.one;
            fillRT.offsetMin = Vector2.zero; fillRT.offsetMax = Vector2.zero;
            var fillImg = fillGo.AddComponent<Image>();
            fillImg.color = sliderFillColor;
            ApplyRounded(fillImg);

            var handleAreaGo = new GameObject("Handle Slide Area", typeof(RectTransform));
            var handleAreaRT = handleAreaGo.GetComponent<RectTransform>();
            handleAreaRT.SetParent(sliderRT, false);
            handleAreaRT.anchorMin = Vector2.zero; handleAreaRT.anchorMax = Vector2.one;
            handleAreaRT.offsetMin = new Vector2(10f, 0f);
            handleAreaRT.offsetMax = new Vector2(-10f, 0f);

            var handleGo = new GameObject("Handle", typeof(RectTransform));
            var handleRT = handleGo.GetComponent<RectTransform>();
            handleRT.SetParent(handleAreaRT, false);
            // Handle perfectamente circular: anchor/pivot Y centrados (X lo sobrescribe Slider segun value).
            // sizeDelta cuadrado y preserveAspect=true evitan que el sprite se distorsione.
            handleRT.anchorMin = new Vector2(0.5f, 0.5f);
            handleRT.anchorMax = new Vector2(0.5f, 0.5f);
            handleRT.pivot = new Vector2(0.5f, 0.5f);
            handleRT.sizeDelta = new Vector2(32f, 32f);
            var handleImg = handleGo.AddComponent<Image>();
            handleImg.sprite = CreateCircleSprite(128);
            handleImg.color = sliderHandleColor;
            handleImg.preserveAspect = true;

            var slider = sliderGo.AddComponent<Slider>();
            slider.fillRect = fillRT;
            slider.handleRect = handleRT;
            slider.targetGraphic = handleImg;
            slider.direction = Slider.Direction.LeftToRight;
            slider.minValue = min;
            slider.maxValue = max;
            slider.wholeNumbers = false;
            slider.onValueChanged.AddListener((v) => onChanged?.Invoke(v));
            // Re-asegurar dimensiones del handle DESPUES de configurar Slider (que podria
            // resetear anchors al asignar handleRect). Mantiene el handle perfectamente cuadrado.
            handleRT.anchorMin = new Vector2(handleRT.anchorMin.x, 0.5f);
            handleRT.anchorMax = new Vector2(handleRT.anchorMax.x, 0.5f);
            handleRT.pivot = new Vector2(0.5f, 0.5f);
            handleRT.sizeDelta = new Vector2(32f, 32f);

            // Value label (a la derecha)
            // Posicion: 30px a la derecha del borde derecho del slider, fuera del fill
            // (sino al 100% el fill se metia sobre el texto).
            float sliderRightEdge = 60f + (controlColWidth - 20f) * 0.5f;        // = 300
            float valueCenterX = sliderRightEdge + 30f + valueColWidth * 0.5f;   // = 385
            valueText = MakeText(rowGo.transform, "Value", "", 18, FontStyle.Bold, textColor,
                new Vector2(valueCenterX, 0f), new Vector2(valueColWidth, 30f));
            valueText.alignment = TextAnchor.MiddleLeft; // % pegado al slider, no al borde derecho del rect

            row.control = slider;
            row.valueLabel = valueText;
            row.label = labelTxt;
            rows.Add(row);

            y -= rowHeight;
            return slider;
        }

        private Toggle AddToggleRow(Transform parent, ref float y, string labelText, string description,
            System.Action<bool> onChanged, SettingsTab tab)
        {
            var row = MakeRow(parent, y, labelText, description, tab, out var rowGo, out var rowBg, out var labelTxt);

            // Switch (estilo on/off moderno) — mucho mas visible que un checkbox sobre fondo negro.
            var toggleGo = new GameObject("Switch", typeof(RectTransform));
            var togRT = toggleGo.GetComponent<RectTransform>();
            togRT.SetParent(rowGo.transform, false);
            togRT.anchorMin = new Vector2(0.5f, 0.5f);
            togRT.anchorMax = new Vector2(0.5f, 0.5f);
            togRT.pivot = new Vector2(0.5f, 0.5f);
            togRT.sizeDelta = new Vector2(64f, 28f);
            togRT.anchoredPosition = new Vector2(60f - controlColWidth * 0.5f + 32f, 0f);

            // Fondo del switch (cambia de color segun estado), con esquinas redondeadas.
            var bgImg = toggleGo.AddComponent<Image>();
            bgImg.color = new Color(0.25f, 0.22f, 0.22f, 1f); // off color, claro y visible
            ApplyRounded(bgImg);
            // Outline para que destaque sobre el fondo negro absoluto
            var outline = toggleGo.AddComponent<Outline>();
            outline.effectColor = new Color(0.7f, 0.65f, 0.55f, 0.85f);
            outline.effectDistance = new Vector2(1.5f, -1.5f);

            // Indicador (circulo que se desliza de izq a der)
            var indGo = new GameObject("Indicator", typeof(RectTransform));
            var indRT = indGo.GetComponent<RectTransform>();
            indRT.SetParent(togRT, false);
            indRT.anchorMin = new Vector2(0f, 0.5f);
            indRT.anchorMax = new Vector2(0f, 0.5f);
            indRT.pivot = new Vector2(0.5f, 0.5f);
            indRT.sizeDelta = new Vector2(22f, 22f);
            indRT.anchoredPosition = new Vector2(SWITCH_OFF_X, 0f);
            var indImg = indGo.AddComponent<Image>();
            indImg.sprite = CreateCircleSprite(64);
            indImg.color = new Color(0.95f, 0.93f, 0.85f, 1f);
            indImg.raycastTarget = false;

            var toggle = toggleGo.AddComponent<Toggle>();
            toggle.targetGraphic = bgImg;
            // Sin Toggle.graphic — la sincronizacion visual la hacemos manualmente.
            toggle.graphic = null;
            var tColors = toggle.colors;
            tColors.normalColor = Color.white;
            tColors.highlightedColor = new Color(1.05f, 1.05f, 1.05f, 1f);
            tColors.selectedColor = new Color(1.1f, 1.1f, 1.1f, 1f);
            tColors.pressedColor = new Color(0.9f, 0.85f, 0.7f, 1f);
            tColors.fadeDuration = 0.1f;
            toggle.colors = tColors;
            toggle.onValueChanged.AddListener((v) => {
                onChanged?.Invoke(v);
                UpdateSwitchVisual(toggle, bgImg, indRT);
            });

            // Cachear refs para que LoadValuesIntoUI pueda refrescar el visual.
            invertYBgImg = bgImg;
            invertYIndRT = indRT;

            row.control = toggle;
            row.label = labelTxt;
            rows.Add(row);

            y -= rowHeight;
            return toggle;
        }

        private void UpdateSwitchVisual(Toggle toggle, Image bgImg, RectTransform indRT)
        {
            if (toggle == null || bgImg == null || indRT == null) return;
            bool on = toggle.isOn;
            indRT.anchoredPosition = new Vector2(on ? SWITCH_ON_X : SWITCH_OFF_X, 0f);
            bgImg.color = on
                ? new Color(sliderFillColor.r, sliderFillColor.g, sliderFillColor.b, 0.95f)
                : new Color(0.25f, 0.22f, 0.22f, 1f);
        }

        private void AddMicTestRow(Transform parent, ref float y, string description, SettingsTab tab)
        {
            var row = MakeRow(parent, y, "Microfono", description, tab, out var rowGo, out var rowBg, out var labelTxt);

            // Boton "Probar microfono"
            float btnW = 200f;
            var btnGo = new GameObject("MicTestBtn", typeof(RectTransform));
            var btnRT = btnGo.GetComponent<RectTransform>();
            btnRT.SetParent(rowGo.transform, false);
            btnRT.anchorMin = new Vector2(0.5f, 0.5f);
            btnRT.anchorMax = new Vector2(0.5f, 0.5f);
            btnRT.pivot = new Vector2(0.5f, 0.5f);
            btnRT.sizeDelta = new Vector2(btnW, 36f);
            btnRT.anchoredPosition = new Vector2(60f - controlColWidth * 0.5f + btnW * 0.5f, 0f);
            var micBtnImg = btnGo.AddComponent<Image>();
            micBtnImg.color = buttonNormalColor;
            ApplyRounded(micBtnImg);

            micTestButton = btnGo.AddComponent<Button>();
            var bC = micTestButton.colors;
            bC.normalColor = buttonNormalColor;
            bC.highlightedColor = buttonHoverColor;
            bC.pressedColor = buttonPressedColor;
            bC.selectedColor = buttonHoverColor;
            bC.fadeDuration = 0.1f;
            micTestButton.colors = bC;
            micTestButton.onClick.AddListener(ToggleMicTest);

            var lblGo = new GameObject("Lbl", typeof(RectTransform));
            var lblRT = lblGo.GetComponent<RectTransform>();
            lblRT.SetParent(btnGo.transform, false);
            lblRT.anchorMin = Vector2.zero; lblRT.anchorMax = Vector2.one;
            lblRT.offsetMin = Vector2.zero; lblRT.offsetMax = Vector2.zero;
            var lbl = lblGo.AddComponent<Text>();
            lbl.font = GetDefaultFont();
            lbl.text = "Probar microfono";
            lbl.alignment = TextAnchor.MiddleCenter;
            lbl.fontSize = 16;
            lbl.color = textColor;
            lbl.raycastTarget = false;

            // Barra de nivel del mic (a la derecha del boton)
            float barW = 220f;
            var barBgGo = new GameObject("MicBarBg", typeof(RectTransform));
            var barBgRT = barBgGo.GetComponent<RectTransform>();
            barBgRT.SetParent(rowGo.transform, false);
            barBgRT.anchorMin = new Vector2(0.5f, 0.5f);
            barBgRT.anchorMax = new Vector2(0.5f, 0.5f);
            barBgRT.pivot = new Vector2(0.5f, 0.5f);
            barBgRT.sizeDelta = new Vector2(barW, 18f);
            barBgRT.anchoredPosition = new Vector2(60f - controlColWidth * 0.5f + btnW + 30f + barW * 0.5f, 0f);
            var barBgImg = barBgGo.AddComponent<Image>();
            barBgImg.color = sliderBgColor;
            ApplyRounded(barBgImg);

            var barFillGo = new GameObject("MicBarFill", typeof(RectTransform));
            micLevelBarFillRT = barFillGo.GetComponent<RectTransform>();
            micLevelBarFillRT.SetParent(barBgRT, false);
            micLevelBarFillRT.anchorMin = new Vector2(0f, 0f);
            micLevelBarFillRT.anchorMax = new Vector2(0f, 1f);
            micLevelBarFillRT.pivot = new Vector2(0f, 0.5f);
            micLevelBarFillRT.anchoredPosition = new Vector2(2f, 0f);
            micLevelBarBaseWidth = barW - 4f;
            micLevelBarFillRT.sizeDelta = new Vector2(0f, -4f);
            var barFillImg = barFillGo.AddComponent<Image>();
            barFillImg.color = sliderFillColor;
            ApplyRounded(barFillImg);

            // Status text debajo del row mic test
            micTestStatusText = MakeText(rowGo.transform, "MicStatus", "", 13, FontStyle.Italic,
                new Color(textColor.r, textColor.g, textColor.b, 0.65f),
                new Vector2(60f, -22f), new Vector2(controlColWidth + 100f, 18f));

            row.control = micTestButton;
            row.label = labelTxt;
            rows.Add(row);

            y -= rowHeight;
        }

        private Row MakeRow(Transform parent, float y, string labelText, string description, SettingsTab tab,
            out GameObject rowGo, out Image rowBg, out Text labelTextOut)
        {
            rowGo = new GameObject("Row_" + labelText, typeof(RectTransform));
            var rt = rowGo.GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(contentWidth, rowHeight - 6f);
            rt.anchoredPosition = new Vector2(0f, y);

            // Background invisible para highlight
            rowBg = rowGo.AddComponent<Image>();
            rowBg.color = new Color(rowSelectedColor.r, rowSelectedColor.g, rowSelectedColor.b, 0f);
            rowBg.raycastTarget = false;

            // CanvasGroup para stagger animation
            rowGo.AddComponent<CanvasGroup>();

            // Label (columna izquierda)
            labelTextOut = MakeText(rowGo.transform, "Label", labelText, 20, FontStyle.Normal, labelColor,
                new Vector2(-contentWidth * 0.5f + labelColWidth * 0.5f + 20f, 0f),
                new Vector2(labelColWidth, rowHeight - 10f));
            labelTextOut.alignment = TextAnchor.MiddleLeft;
            // Sombra para legibilidad sobre la imagen del menu
            var lblShadow = labelTextOut.gameObject.AddComponent<Shadow>();
            lblShadow.effectColor = new Color(0f, 0f, 0f, 0.7f);
            lblShadow.effectDistance = new Vector2(1f, -1f);

            return new Row { rowGo = rowGo, bg = rowBg, label = labelTextOut, description = description, tab = tab };
        }

        // ---------- helpers genericos ----------

        private Button MakeButton(Transform parent, string name, string label, Vector2 anchoredPos, Vector2 sizeDelta, System.Action onClick)
        {
            var go = new GameObject(name, typeof(RectTransform));
            var rt = go.GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = sizeDelta;
            rt.anchoredPosition = anchoredPos;
            var btnImg = go.AddComponent<Image>();
            btnImg.color = buttonNormalColor;
            ApplyRounded(btnImg);
            var btn = go.AddComponent<Button>();
            var c = btn.colors;
            c.normalColor = buttonNormalColor;
            c.highlightedColor = buttonHoverColor;
            c.pressedColor = buttonPressedColor;
            c.selectedColor = buttonHoverColor;
            c.fadeDuration = 0.1f;
            btn.colors = c;
            btn.onClick.AddListener(() => onClick?.Invoke());

            var lblGo = new GameObject("Lbl", typeof(RectTransform));
            var lblRT = lblGo.GetComponent<RectTransform>();
            lblRT.SetParent(go.transform, false);
            lblRT.anchorMin = Vector2.zero; lblRT.anchorMax = Vector2.one;
            lblRT.offsetMin = Vector2.zero; lblRT.offsetMax = Vector2.zero;
            var lbl = lblGo.AddComponent<Text>();
            lbl.font = GetDefaultFont();
            lbl.text = label;
            lbl.alignment = TextAnchor.MiddleCenter;
            lbl.fontSize = 16;
            lbl.fontStyle = FontStyle.Bold;
            lbl.color = textColor;
            lbl.raycastTarget = false;
            return btn;
        }

        private Text MakeText(Transform parent, string name, string content, int size, FontStyle style, Color color,
            Vector2 anchoredPos, Vector2 sizeDelta)
        {
            var go = new GameObject(name, typeof(RectTransform));
            var rt = go.GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = sizeDelta;
            rt.anchoredPosition = anchoredPos;
            var t = go.AddComponent<Text>();
            t.font = GetDefaultFont();
            t.text = content;
            t.alignment = TextAnchor.MiddleCenter;
            t.fontSize = size;
            t.fontStyle = style;
            t.color = color;
            t.raycastTarget = false;
            return t;
        }

        private static Font GetDefaultFont()
        {
            Font f = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (f == null) f = Resources.GetBuiltinResource<Font>("Arial.ttf");
            return f;
        }

    }
}
