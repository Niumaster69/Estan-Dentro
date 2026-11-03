using UnityEngine;
using UnityEngine.SceneManagement;
using EstanDentro.Mente;

namespace EstanDentro.Audio
{
    /// <summary>
    /// Música por capas que sigue la curva de tensión (01_Documentacion/GUION_MAESTRO.md §4).
    ///   Normal tranquilo → sin música (solo ambiente). Estrés alto → inquietud. Pesadilla → pesadilla. Alterado → persecución.
    ///   Recuerdos de Pa → tema de Pa. Entrar a una Pesadilla → golpe corto.
    /// Las capas siempre se funden (nunca cortes). Pistas: Kevin MacLeod (incompetech.com), CC-BY 4.0.
    /// </summary>
    public class MusicaCapas : MonoBehaviour
    {
        enum Capa { Tema, Inquietud, Pesadilla, Persecucion }
        static readonly string[] Pistas = { "Musica/tema_pa", "Musica/inquietud", "Musica/pesadilla", "Musica/persecucion" };
        static readonly float[] Maximo = { 0.45f, 0.30f, 0.42f, 0.55f };
        const float SEG_FUNDIDO = 3f;

        static MusicaCapas inst;
        /// <summary>Un recuerdo de Pa suena (RecuerdoRespirar): manda el tema de Pa y calla lo demás.</summary>
        public static bool EnRecuerdo { get; set; }
        /// <summary>Una escena con su propia música (el final del aula de música): todo calla.</summary>
        public static bool Silencio { get; set; }

        AudioSource[] capas;
        AudioSource golpe;
        EstadoMente.Estado antes = EstadoMente.Estado.Normal;
        float golpeHasta;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Instalar()
        {
            SceneManager.sceneLoaded += (s, modo) => { if (modo == LoadSceneMode.Single) Revisar(s); };
            Revisar(SceneManager.GetActiveScene());
        }

        static void Revisar(Scene s)
        {
            EnRecuerdo = false; Silencio = false;
            if (s.name == "MainMenu") TemaEnMenu();
            bool colegio = s.name == "Colegio";
            if (colegio && !inst) inst = new GameObject("MusicaCapas").AddComponent<MusicaCapas>();
            else if (!colegio && inst) { Destroy(inst.gameObject); inst = null; }
        }

        void Awake()
        {
            capas = new AudioSource[Pistas.Length];
            for (int i = 0; i < Pistas.Length; i++)
            {
                var a = gameObject.AddComponent<AudioSource>();
                a.clip = Resources.Load<AudioClip>(Pistas[i]); a.loop = true; a.volume = 0f; a.spatialBlend = 0f; a.ignoreListenerPause = true;
                if (a.clip) a.Play();
                capas[i] = a;
            }
            golpe = gameObject.AddComponent<AudioSource>();
            golpe.clip = Resources.Load<AudioClip>("Musica/golpe"); golpe.spatialBlend = 0f; golpe.volume = 0f;
        }

        void Update()
        {
            var e = EstadoMente.Actual;
            if (e == EstadoMente.Estado.Pesadilla && antes == EstadoMente.Estado.Normal && golpe.clip && !Silencio)
            {
                golpe.time = 0f; golpe.volume = 0.6f * Volumen(); golpe.Play(); golpeHasta = Time.unscaledTime + 5f;
            }
            antes = e;
            if (golpe.isPlaying && Time.unscaledTime > golpeHasta) golpe.volume = Mathf.MoveTowards(golpe.volume, 0f, Time.unscaledDeltaTime * 0.3f);
            if (golpe.isPlaying && golpe.volume <= 0.001f) golpe.Stop();

            var meta = new float[capas.Length];
            if (!Silencio)
            {
                if (EnRecuerdo) meta[(int)Capa.Tema] = 1f;
                else if (e == EstadoMente.Estado.Alterado) { meta[(int)Capa.Persecucion] = 1f; meta[(int)Capa.Pesadilla] = 0.3f; }
                else if (e == EstadoMente.Estado.Pesadilla) meta[(int)Capa.Pesadilla] = 1f;
                else
                {
                    float est = Stress.StressSystem.Instance ? Stress.StressSystem.Instance.Normalized : 0f;
                    meta[(int)Capa.Inquietud] = Mathf.InverseLerp(0.4f, 0.75f, est);     // solo con miedo de verdad
                }
            }
            float paso = Time.unscaledDeltaTime / SEG_FUNDIDO, vol = Volumen();
            for (int i = 0; i < capas.Length; i++)
                capas[i].volume = Mathf.MoveTowards(capas[i].volume, meta[i] * Maximo[i] * vol, paso * Maximo[i]);
        }

        /// <summary>El menú presenta el juego triste y misterioso, no gritando: su música pasa a ser el tema de Pa.</summary>
        static void TemaEnMenu()
        {
            var tema = Resources.Load<AudioClip>(Pistas[(int)Capa.Tema]); if (!tema) return;
            if (AudioManager.Instance != null) AudioManager.Instance.PlayMusic(tema, 2f);
        }

        static float Volumen() => UI.Settings.MusicVolume;
    }
}
