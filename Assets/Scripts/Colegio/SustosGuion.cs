using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace EstanDentro.Colegio
{
    /// <summary>
    /// Sustos en momentos fijos de la ruta (GUION_MAESTRO §3), no según qué casillero se abra:
    ///   1 minuto después de aprender a respirar → «cae» en un casillero del 4°B (algo rueda; se calma solo).
    ///   15 s después de caer en la rectoría     → «celular»: vibra, «Pa: ¿Dónde estás, mijo?» (la entrada al recuerdo).
    ///   8 s después de que el pasillo se rompe  → «susurro» detrás de Mateo.
    /// Entre dos sustos pasan al menos 2 minutos (cuenta también los de los casilleros).
    /// </summary>
    public class SustosGuion : MonoBehaviour
    {
        const float SEPARACION = 120f;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Instalar()
        {
            SceneManager.sceneLoaded += (s, modo) => { if (modo == LoadSceneMode.Single && s.name == "Colegio") new GameObject("SustosGuion").AddComponent<SustosGuion>(); };
            if (SceneManager.GetActiveScene().name == "Colegio") new GameObject("SustosGuion").AddComponent<SustosGuion>();
        }

        IEnumerator Start()
        {
            yield return Esperar("despues_del_apagon", 60f, "cae", 10f);
            yield return Esperar("rectoria_dentro", 15f, "celular", 14f);
            yield return Esperar("pasillo_4b", 8f, "susurro", 14f);
        }

        /// <summary>Espera a llegar al punto, deja pasar unos segundos y da el susto en el casillero más cercano (si lo hay).</summary>
        IEnumerator Esperar(string punto, float despues, string tipo, float radio)
        {
            while (!PuntoControl.Visitado(punto)) yield return null;
            yield return new WaitForSeconds(despues);
            while (Time.time - Sustos.UltimoSusto < SEPARACION || Ocupado()) yield return null;
            if (Exploracion.Activo || PuntoControl.Ultimo != punto) yield break;      // ya siguió de largo: el susto sería fuera de lugar
            var cas = Cercano(radio);
            if (cas) yield return Sustos.Ejecutar(tipo, cas);
        }

        static bool Ocupado() => RecuerdoRespirar.Activo || PuntoControl.Desmayando || UI.OverlayBlocker.IsBlocking || Time.timeScale == 0f;

        static Casillero Cercano(float radio)
        {
            var j = FindAnyObjectByType<Player.PlayerController>(); if (!j) return null;
            Casillero mejor = null; float dMin = radio;
            foreach (var c in FindObjectsByType<Casillero>(FindObjectsSortMode.None))
            {
                float d = Vector3.Distance(c.transform.position, j.transform.position);
                if (d < dMin && Mathf.Abs(c.transform.position.y - j.transform.position.y) < 2f) { dMin = d; mejor = c; }
            }
            return mejor;
        }
    }
}
