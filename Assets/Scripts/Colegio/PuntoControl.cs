using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using EstanDentro.UI;

namespace EstanDentro.Colegio
{
    /// <summary>
    /// Puntos de control del capítulo 1 (GUION_MAESTRO §5): después del apagón, en la rectoría, al volver al 4°B y en el
    /// pasillo del piso 3. Si el Observador atrapa a Mateo (o colapsa por estrés) se desmaya y despierta en el último
    /// punto, sin perder lo que lleva; antes se empezaba el capítulo desde cero.
    /// </summary>
    public class PuntoControl : MonoBehaviour
    {
        static Vector3 pos; static float rumbo; static string nombre;
        public static bool Hay => !string.IsNullOrEmpty(nombre);
        /// <summary>El último punto alcanzado (despues_del_apagon, rectoria_dentro, 4b_desde_ducto, pasillo_4b).</summary>
        public static string Ultimo => nombre;
        static readonly System.Collections.Generic.HashSet<string> visitados = new System.Collections.Generic.HashSet<string>();
        public static bool Visitado(string cual) => visitados.Contains(cual);
        public static bool Desmayando { get; private set; }
        static PuntoControl inst;
        Image negro;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Instalar() => SceneManager.sceneLoaded += (s, modo) => { if (modo == LoadSceneMode.Single) { nombre = null; Desmayando = false; visitados.Clear(); } };

        public static void Guardar(string cual)
        {
            var j = FindAnyObjectByType<Player.PlayerController>(); if (!j) return;
            pos = j.transform.position; rumbo = j.transform.eulerAngles.y; nombre = cual; visitados.Add(cual);
            Debug.Log($"[PuntoControl] {cual} en {pos}");
        }

        public static void Desmayar()
        {
            if (Desmayando || !Hay) return;
            if (!inst) { inst = new GameObject("PuntoControl").AddComponent<PuntoControl>(); inst.Construir(); }
            inst.StartCoroutine(inst.DesmayoCo());
        }

        IEnumerator DesmayoCo()
        {
            Desmayando = true;
            var j = FindAnyObjectByType<Player.PlayerController>();
            if (j) j.InputEnabled = false;
            yield return Fundir(0f, 1f, 1.2f);
            Time.timeScale = 1f;
            Stress.StressSystem.Instance?.ResetTo(Stress.StressSystem.Instance.MaxStress * 0.35f);
            FindAnyObjectByType<Mente.Observador>()?.Retirar(15f);
            if (Mente.EstadoMente.Actual == Mente.EstadoMente.Estado.Alterado) Mente.EstadoMente.Ir(Mente.EstadoMente.Estado.Pesadilla);
            if (j)
            {
                j.Teletransportar(pos);
                j.transform.rotation = Quaternion.Euler(0f, rumbo, 0f);
                j.SetPitch(0f);
            }
            yield return new WaitForSecondsRealtime(1.5f);
            if (j) j.InputEnabled = true;
            yield return Fundir(1f, 0f, 1.2f);
            ObjectiveHUD.Notify("…Me desmayé. Respira, Mateo. Despacio.", 3f);
            Desmayando = false;
        }

        IEnumerator Fundir(float de, float a, float seg)
        {
            for (float t = 0f; t < seg; t += Time.unscaledDeltaTime) { negro.color = new Color(0, 0, 0, Mathf.Lerp(de, a, t / seg)); yield return null; }
            negro.color = new Color(0, 0, 0, a);
        }

        void Construir()
        {
            var cv = gameObject.AddComponent<Canvas>(); cv.renderMode = RenderMode.ScreenSpaceOverlay; cv.sortingOrder = 290;
            negro = new GameObject("Negro", typeof(RectTransform)).AddComponent<Image>(); negro.transform.SetParent(transform, false);
            var r = (RectTransform)negro.transform; r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.offsetMin = r.offsetMax = Vector2.zero;
            negro.color = new Color(0, 0, 0, 0); negro.raycastTarget = false;
        }
    }
}
