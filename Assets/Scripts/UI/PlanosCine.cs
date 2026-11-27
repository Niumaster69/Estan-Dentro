using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace EstanDentro.UI
{
    /// <summary>
    /// Modo "-planos carpeta": abre el colegio, apaga jugador e interfaz y graba planos de cine (paneos, giros, travellings)
    /// alrededor de puntos seguros de la escena. Cuadros PNG a 30 cps en la carpeta. Para tráileres; no afecta el juego normal.
    /// </summary>
    public class PlanosCine : MonoBehaviour
    {
        string carpeta; int cuadro; Camera cam;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Arrancar()
        {
            var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, "-planos");
            if (i < 0) return;
            var go = new GameObject("_PlanosCine"); DontDestroyOnLoad(go);
            var p = go.AddComponent<PlanosCine>(); p.carpeta = i + 1 < a.Length ? a[i + 1] : "planos";
            Directory.CreateDirectory(p.carpeta);
        }

        IEnumerator Start()
        {
            Application.runInBackground = true;
            SceneManager.LoadScene("Colegio");
            yield return new WaitForSecondsRealtime(4f);
            Preparar();
            foreach (var p in PlanosLista.Todos(this)) yield return p;
            Time.captureFramerate = 0;
            Application.Quit();
        }

        void Preparar()
        {
            foreach (var mb in FindObjectsByType<Player.PlayerController>(FindObjectsSortMode.None)) mb.InputEnabled = false;
            cam = Camera.main; cam.transform.SetParent(null, true);
            foreach (var b in cam.GetComponents<MonoBehaviour>()) if (b.GetType().Namespace != null && b.GetType().Namespace.StartsWith("EstanDentro")) b.enabled = false;
            cam.fieldOfView = 50f;
            if (Mente.Observador.Instancia) Mente.Observador.Pausado = true;
            Time.captureFramerate = 30;
        }

        public static Vector3 Punto(string nombre, Vector3 siNo)
        {
            var g = GameObject.Find(nombre); return g ? g.transform.position : siNo;
        }

        /// <summary>Mueve la cámara de (posA, rotA) a (posB, rotB) en 'seg' segundos con curva suave, grabando cada cuadro.</summary>
        public IEnumerator Plano(string nombre, Vector3 posA, Vector3 rotA, Vector3 posB, Vector3 rotB, float seg, float fov = 50f)
        {
            int n = Mathf.RoundToInt(seg * 30f);
            cam.fieldOfView = fov;
            for (int f = 0; f < n; f++)
            {
                float t = Mathf.SmoothStep(0f, 1f, f / (float)(n - 1));
                cam.transform.SetPositionAndRotation(Vector3.Lerp(posA, posB, t), Quaternion.Euler(Vector3.Lerp(rotA, rotB, t)));
                yield return new WaitForEndOfFrame();
                ScreenCapture.CaptureScreenshot(Path.Combine(carpeta, $"f_{cuadro++:D5}.png"));
                yield return null;
            }
            File.AppendAllText(Path.Combine(carpeta, "planos.txt"), $"{nombre} {cuadro - n} {cuadro - 1}\n");
        }

        /// <summary>Dirección (grados) con más espacio libre desde 'pos': evita planos contra la pared.</summary>
        public static float MejorRumbo(Vector3 pos, float cerca = -1f, float rango = 180f)
        {
            float mejor = 0f, dist = -1f;
            for (int i = 0; i < 72; i++)
            {
                float y = cerca < 0f ? i * 5f : cerca - rango + i * (2f * rango / 72f);
                var d = Quaternion.Euler(0f, y, 0f) * Vector3.forward;
                float l = Physics.Raycast(pos, d, out var h, 40f, ~0, QueryTriggerInteraction.Ignore) ? h.distance : 40f;
                if (l > dist) { dist = l; mejor = y; }
            }
            return mejor;
        }

        /// <summary>Plano que gira y a mitad del giro entra el estado 'e' (la Pesadilla se pone delante de la cámara).</summary>
        public IEnumerator GiroConCambio(string nombre, Vector3 pos, Vector3 rotA, Vector3 rotB, float seg, Mente.EstadoMente.Estado e)
        {
            int n = Mathf.RoundToInt(seg * 30f), mitad = n / 3;
            for (int f = 0; f < n; f++)
            {
                if (f == mitad) Mente.EstadoMente.Ir(e);
                float t = Mathf.SmoothStep(0f, 1f, f / (float)(n - 1));
                cam.transform.SetPositionAndRotation(pos, Quaternion.Euler(Vector3.Lerp(rotA, rotB, t)));
                yield return new WaitForEndOfFrame();
                ScreenCapture.CaptureScreenshot(Path.Combine(carpeta, $"f_{cuadro++:D5}.png"));
                yield return null;
            }
            File.AppendAllText(Path.Combine(carpeta, "planos.txt"), $"{nombre} {cuadro - n} {cuadro - 1}\n");
        }

        public IEnumerator Estado(Mente.EstadoMente.Estado e, float espera = 2.5f)
        {
            Time.captureFramerate = 0;
            Mente.EstadoMente.Ir(e);
            yield return new WaitForSecondsRealtime(espera);
            Time.captureFramerate = 30;
        }

        /// <summary>El Observador aparece un instante, lejos y en sombra, delante de la cámara.</summary>
        public void Asomar(Vector3 donde, bool visible)
        {
            var o = Mente.Observador.Instancia; if (!o) return;
            if (visible) { o.gameObject.SetActive(true); o.transform.position = donde; o.transform.LookAt(new Vector3(cam.transform.position.x, donde.y, cam.transform.position.z)); }
            else o.gameObject.SetActive(false);
        }
    }
}
