using UnityEngine;
using UnityEngine.InputSystem;

namespace EstanDentro.Breathing
{
    /// <summary>
    /// Respirar de verdad con el control (todo en L2):
    ///  1. Se aprieta L2: el gatillo queda trabado medio segundo mientras el micrófono del control escucha el ambiente.
    ///  2. "Clic": vibra y se desbloquea.
    ///  3. INHALA: el gatillo se va ablandando y se aprieta despacio, al ritmo de la guía.
    ///     SOSTÉN: pared donde quedó el dedo (no deja apretar más).
    ///     SUSPIRA: el gatillo empuja para afuera (fuerza + pulso) y el micrófono oye el soplido de verdad.
    /// Sin micrófono vale soltar el gatillo despacio.
    /// </summary>
    public static class RespiracionMando
    {
        public const float TiempoEscucha = 0.5f;
        const float TiempoClic = 0.12f;
        public enum Fase { Inhala, Sostiene, Suspira }

        static float escuchaDesde = -1f, ruidoSuma, clicHasta = -1f, paredEn;
        static int ruidoMuestras;

        public static float L2 { get { var gp = Gamepad.current; return gp != null ? gp.leftTrigger.ReadValue() : 0f; } }
        public static bool Apretado => L2 > 0.25f;

        static BreathingInputProvider Mic
        {
            get
            {
                if (BreathingInputProvider.Instance == null)
                {
                    var go = new GameObject("_Microfono"); Object.DontDestroyOnLoad(go);
                    go.AddComponent<BreathingInputProvider>();
                }
                return BreathingInputProvider.Instance;
            }
        }

        public static bool HayMic => Mic != null && Mic.Mode == BreathingInputProvider.InputMode.Microphone;
        public static bool Soplando => HayMic && Mic.IsExhalingNow();

        /// <summary>Al apretar L2: abre el micrófono y traba el gatillo mientras escucha el ambiente.</summary>
        public static void EmpezarEscucha()
        {
            escuchaDesde = Time.unscaledTime; ruidoSuma = 0f; ruidoMuestras = 0;
            var m = Mic;
            if (m != null && m.MicAvailable) m.TryStartMic();
            GatilloAdaptativo.Pared(0.15f);
        }

        /// <summary>Durante la escucha. Devuelve true cuando ya terminó (y deja calibrado el micrófono).</summary>
        public static bool Escuchar()
        {
            var m = Mic;
            if (m != null && m.CurrentRms > 0f) { ruidoSuma += m.CurrentRms; ruidoMuestras++; }
            if (Time.unscaledTime - escuchaDesde < TiempoEscucha) return false;
            if (m != null && ruidoMuestras > 0)
            {
                float ruido = ruidoSuma / ruidoMuestras;
                float soplo = m.ExhaleRms > ruido * 1.5f ? m.ExhaleRms : ruido * 3f + 0.01f;   // la calibración guardada, o una estimada
                m.ApplyCalibration(ruido, soplo);
            }
            clicHasta = Time.unscaledTime + TiempoClic;
            GatilloAdaptativo.Vibrar(60f, 1f, 0f);                                          // el "clic" de desbloqueo
            return true;
        }

        /// <summary>Lo que siente el gatillo en cada momento. p = avance de la fase (0..1).</summary>
        public static void Guiar(Fase f, float p)
        {
            if (Time.unscaledTime < clicHasta) return;
            switch (f)
            {
                case Fase.Inhala:
                    GatilloAdaptativo.Resistencia(0f, Mathf.Lerp(0.55f, 0.08f, p));   // se ablanda: se deja apretar
                    paredEn = L2;
                    break;
                case Fase.Sostiene:
                    GatilloAdaptativo.Pared(Mathf.Clamp(paredEn, 0.1f, 0.95f));        // no deja seguir: aguanta
                    break;
                case Fase.Suspira:
                    // empuja para afuera: pulsos fuertes al principio que se van calmando
                    GatilloAdaptativo.Vibrar(Mathf.Lerp(12f, 5f, p), Mathf.Lerp(1f, 0.35f, p), 0f);
                    break;
            }
        }

        /// <summary>¿Lo está haciendo bien? Inhala = aprieta al ritmo; sostén = no suelta; suspira = sopla (o suelta).</summary>
        public static bool Bien(Fase f, float p)
        {
            float l2 = L2;
            switch (f)
            {
                case Fase.Inhala: return l2 > 0.1f && l2 >= p * 0.55f && !Soplando;
                case Fase.Sostiene: return l2 > 0.35f && !Soplando;
                default: return HayMic ? Soplando : l2 <= Mathf.Max(0.1f, 1f - p * 1.2f);
            }
        }

        public static void Terminar() { escuchaDesde = -1f; GatilloAdaptativo.Soltar(); }
    }
}
