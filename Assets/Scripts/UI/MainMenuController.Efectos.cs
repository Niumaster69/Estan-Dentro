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
        private void Update()
        {
            UpdateSelectedButtonAnimation();
            UpdateTitlePulse();
            UpdateTitleGlitch();
            UpdateIntenseGlitch();
            UpdateKenBurns();
            AutoRestoreSelectionIfLost();
            UpdateEleccion();
        }

        private void UpdateIntenseGlitch()
        {
            if (!intenseGlitchEnabled || glitchBandGOs == null || glitchBandGOs.Length == 0) return;

            if (nextIntenseGlitchTime <= 0f)
                nextIntenseGlitchTime = Time.unscaledTime + Random.Range(intenseGlitchMinInterval, intenseGlitchMaxInterval);

            if (Time.unscaledTime > nextIntenseGlitchTime && Time.unscaledTime > intenseGlitchEndsAt)
            {
                intenseGlitchEndsAt = Time.unscaledTime + intenseGlitchDuration;
                nextIntenseGlitchTime = Time.unscaledTime + Random.Range(intenseGlitchMinInterval, intenseGlitchMaxInterval);
                ActivateGlitchBands();
            }
            else if (Time.unscaledTime > intenseGlitchEndsAt && glitchBandGOs[0].activeSelf)
            {
                DeactivateGlitchBands();
            }
        }

        private void ActivateGlitchBands()
        {
            if (intenseGlitchColors == null || intenseGlitchColors.Length == 0) return;
            int active = Random.Range(2, glitchBandGOs.Length + 1);
            for (int i = 0; i < glitchBandGOs.Length; i++)
            {
                if (i < active)
                {
                    var rt = glitchBandRTs[i];
                    rt.sizeDelta = new Vector2(0f, Random.Range(glitchBandMinHeight, glitchBandMaxHeight));
                    rt.anchoredPosition = new Vector2(0f, Random.Range(-440f, 440f));
                    glitchBandImgs[i].color = intenseGlitchColors[Random.Range(0, intenseGlitchColors.Length)];
                    glitchBandGOs[i].SetActive(true);
                }
                else
                {
                    glitchBandGOs[i].SetActive(false);
                }
            }
            // Shift sutil de la imagen de fondo (similar al titulo)
            backgroundGlitchOffset = new Vector2(
                Random.Range(-backgroundGlitchShift, backgroundGlitchShift),
                Random.Range(-backgroundGlitchShift * 0.4f, backgroundGlitchShift * 0.4f));
        }

        private void DeactivateGlitchBands()
        {
            for (int i = 0; i < glitchBandGOs.Length; i++)
                glitchBandGOs[i].SetActive(false);
            backgroundGlitchOffset = Vector2.zero;
        }

        private void UpdateKenBurns()
        {
            if (backgroundImageRT == null) return;
            float t = Time.unscaledTime * kenBurnsSpeed;
            float scale = 1f;
            float panX = 0f, panY = 0f;
            if (kenBurnsPan)
            {
                float zoomCycle = (Mathf.Sin(t) + 1f) * 0.5f;
                scale = 1f + kenBurnsZoom * zoomCycle;
                panX = Mathf.Sin(t * 0.7f) * 18f;
                panY = Mathf.Cos(t * 0.5f) * 12f;
            }
            backgroundImageRT.localScale = new Vector3(scale, scale, 1f);
            // Suma el shift sutil del Intense Glitch al pan de Ken Burns
            backgroundImageRT.anchoredPosition = new Vector2(panX, panY) + backgroundGlitchOffset;
        }

        private void UpdateTitlePulse()
        {
            if (titleText == null) return;
            float pulse = Mathf.Sin(Time.unscaledTime * titlePulseSpeed) * titlePulseAmplitude;
            float a = Mathf.Clamp01(titleColor.a - titlePulseAmplitude * 0.5f + pulse + titlePulseAmplitude * 0.5f);
            // Solo aplicar pulso si NO hay glitch activo (el glitch maneja su propio color)
            if (Time.unscaledTime > glitchEndsAt)
                titleText.color = new Color(titleColor.r, titleColor.g, titleColor.b, a);
        }

        private void UpdateTitleGlitch()
        {
            if (titleRT == null) return;
            if (nextGlitchTime <= 0f)
                nextGlitchTime = Time.unscaledTime + Random.Range(glitchMinInterval, glitchMaxInterval);

            if (Time.unscaledTime > nextGlitchTime && Time.unscaledTime > glitchEndsAt)
            {
                glitchEndsAt = Time.unscaledTime + glitchDuration;
                nextGlitchTime = Time.unscaledTime + Random.Range(glitchMinInterval, glitchMaxInterval);
                titleRT.anchoredPosition = titleAnchoredOriginalPos +
                    new Vector2(Random.Range(-glitchMaxShift, glitchMaxShift),
                                Random.Range(-glitchMaxShift * 0.4f, glitchMaxShift * 0.4f));
                titleText.color = glitchColor;
            }
            else if (Time.unscaledTime > glitchEndsAt && titleRT.anchoredPosition != titleAnchoredOriginalPos)
            {
                titleRT.anchoredPosition = titleAnchoredOriginalPos;
                // El color lo restaura UpdateTitlePulse en el siguiente frame
            }
        }

        private void UpdateSelectedButtonAnimation()
        {
            if (buttonRTs == null) return;
            var selected = EventSystem.current?.currentSelectedGameObject;
            for (int i = 0; i < buttonRTs.Length; i++)
            {
                if (buttonRTs[i] == null) continue;
                bool isSel = selected != null && buttonRTs[i].gameObject == selected;
                Vector3 target = isSel ? Vector3.one * selectedButtonScale : Vector3.one;
                buttonRTs[i].localScale = Vector3.Lerp(buttonRTs[i].localScale, target, Time.unscaledDeltaTime * selectedLerpSpeed);
            }
        }

    }
}
