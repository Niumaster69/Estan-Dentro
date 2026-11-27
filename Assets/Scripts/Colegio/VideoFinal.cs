using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

namespace EstanDentro.Colegio
{
    /// <summary>
    /// Video a pantalla completa desde StreamingAssets (escenas renderizadas en Unreal, GUION_MAESTRO §6).
    /// Queda congelado en el último cuadro debajo de los textos del final (canvas 160 &lt; 170 del final).
    /// </summary>
    public static class VideoFinal
    {
        static GameObject actual;

        public static bool Existe(string archivo) => File.Exists(Path.Combine(Application.streamingAssetsPath, archivo));

        public static IEnumerator Reproducir(string archivo, float volumen = 1f)
        {
            if (!Existe(archivo)) { Debug.LogWarning("[VideoFinal] no está " + archivo); yield break; }
            Quitar();
            actual = new GameObject("VideoFinal_" + archivo);
            var cv = actual.AddComponent<Canvas>(); cv.renderMode = RenderMode.ScreenSpaceOverlay; cv.sortingOrder = 160;
            var img = new GameObject("Imagen", typeof(RectTransform)).AddComponent<RawImage>();
            img.transform.SetParent(actual.transform, false);
            var r = (RectTransform)img.transform; r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.offsetMin = r.offsetMax = Vector2.zero;
            img.color = Color.black; img.raycastTarget = false;

            var vp = actual.AddComponent<VideoPlayer>();
            var audio = actual.AddComponent<AudioSource>(); audio.volume = volumen;
            vp.source = VideoSource.Url;
            vp.url = Path.Combine(Application.streamingAssetsPath, archivo);
            vp.playOnAwake = false; vp.isLooping = false; vp.waitForFirstFrame = true;
            vp.renderMode = VideoRenderMode.RenderTexture;
            vp.audioOutputMode = VideoAudioOutputMode.AudioSource; vp.SetTargetAudioSource(0, audio);
            vp.Prepare();
            float espera = 0f;
            while (!vp.isPrepared && espera < 10f) { espera += Time.unscaledDeltaTime; yield return null; }
            if (!vp.isPrepared) { Debug.LogWarning("[VideoFinal] no se pudo preparar " + archivo); Quitar(); yield break; }

            var rt = new RenderTexture((int)vp.width, (int)vp.height, 0);
            vp.targetTexture = rt; img.texture = rt; img.color = Color.white;
            bool termino = false;
            vp.loopPointReached += _ => termino = true;
            vp.Play();
            float tope = (float)vp.length + 3f, t = 0f;
            while (!termino && t < tope) { t += Time.unscaledDeltaTime; yield return null; }
            vp.Pause();   // se queda el último cuadro
        }

        public static void Quitar()
        {
            if (actual) Object.Destroy(actual);
            actual = null;
        }
    }
}
