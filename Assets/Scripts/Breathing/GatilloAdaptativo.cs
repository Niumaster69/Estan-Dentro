using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.DualShock;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.InputSystem.Utilities;

namespace EstanDentro.Breathing
{
    /// <summary>
    /// Gatillo adaptativo L2 del DualSense (por cable USB): le pone resistencia, una pared o vibración.
    /// Unity no trae esto, así que se manda el reporte de salida 0x02 del control a mano (solo el bloque del gatillo
    /// izquierdo; no toca luces ni motores). Por Bluetooth no hace nada (ese reporte lleva otro formato).
    /// </summary>
    public static class GatilloAdaptativo
    {
        const byte Apagado = 0x05, Continuo = 0x01, Vibracion = 0x06;

        [StructLayout(LayoutKind.Explicit, Size = Tam)]
        struct Reporte : IInputDeviceCommandInfo
        {
            public static FourCC Tipo => new FourCC('H', 'I', 'D', 'O');
            public const int Datos = 48;
            const int B = 8;                          // cabecera del comando (InputDeviceCommand.BaseCommandSize)
            public const int Tam = B + Datos;
            [FieldOffset(0)] public InputDeviceCommand cabecera;
            [FieldOffset(B + 0)] public byte id;
            [FieldOffset(B + 1)] public byte banderas;
            [FieldOffset(B + 22)] public byte modo;
            [FieldOffset(B + 23)] public byte p0;
            [FieldOffset(B + 24)] public byte p1;
            [FieldOffset(B + 25)] public byte p2;
            public FourCC typeStatic => Tipo;
        }

        static (byte, byte, byte, byte) ultimo = (0, 0, 0, 0);
        static float ultimoEn = -1f;
        static bool fallo;

        static DualShockGamepad Control => Gamepad.current as DualShockGamepad;
        public static bool Hay => Control != null && !fallo;

        /// <summary>Sin efecto: el gatillo queda suelto, como siempre.</summary>
        public static void Soltar() => Mandar(Apagado, 0, 0, 0, true);

        /// <summary>Resistencia desde una posición (0 = arriba, 1 = a fondo) con una fuerza (0..1).</summary>
        public static void Resistencia(float desde, float fuerza) =>
            Mandar(Continuo, B255(desde), B255(fuerza), 0, false);

        /// <summary>Pared: desde esa posición no deja apretar más.</summary>
        public static void Pared(float desde) => Mandar(Continuo, B255(desde), 255, 0, false);

        /// <summary>Vibra el gatillo (frecuencia en Hz, fuerza 0..1) a partir de una posición.</summary>
        public static void Vibrar(float hz, float fuerza, float desde) =>
            Mandar(Vibracion, (byte)Mathf.Clamp(hz, 1f, 255f), B255(fuerza), B255(desde), false);

        static byte B255(float v) => (byte)Mathf.RoundToInt(Mathf.Clamp01(v) * 255f);

        static void Mandar(byte modo, byte a, byte b, byte c, bool forzar)
        {
            var gp = Control;
            if (gp == null || fallo) return;
            var nuevo = (modo, a, b, c);
            if (!forzar && nuevo == ultimo) return;
            if (!forzar && Time.unscaledTime - ultimoEn < 0.05f) return;      // máx. 20 por segundo
            ultimo = nuevo; ultimoEn = Time.unscaledTime;
            var r = new Reporte
            {
                cabecera = new InputDeviceCommand(Reporte.Tipo, Reporte.Tam),
                id = 0x02, banderas = 0x08, modo = modo, p0 = a, p1 = b, p2 = c,
            };
            long res = gp.ExecuteCommand(ref r);
            if (res < 0) { fallo = true; Debug.LogWarning($"[Gatillo] El control no aceptó el efecto del L2 (¿Bluetooth?). Código {res}."); }
        }
    }
}
