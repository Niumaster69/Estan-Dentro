using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.DualShock;

namespace EstanDentro.UI
{
    /// <summary>
    /// Sabe si el jugador está usando el control o el teclado (lo último que tocó)
    /// y traduce una tecla del teclado al botón del control que hace lo mismo.
    /// </summary>
    public static class TipoMando
    {
        static bool usandoMando = Gamepad.current != null;
        static int ultimoFrame = -1;

        public static bool UsandoMando { get { Actualizar(); return usandoMando && Gamepad.current != null; } }

        /// <summary>Revisa qué se tocó en este frame. Devuelve true si cambió de teclado a control o al revés.</summary>
        public static bool Actualizar()
        {
            if (ultimoFrame == Time.frameCount) return false;
            ultimoFrame = Time.frameCount;
            bool antes = usandoMando;
            if (TocoMando(Gamepad.current)) usandoMando = true;
            else if (TocoTeclado()) usandoMando = false;
            return antes != usandoMando;
        }

        static bool TocoMando(Gamepad gp)
        {
            if (gp == null) return false;
            return gp.buttonSouth.wasPressedThisFrame || gp.buttonEast.wasPressedThisFrame || gp.buttonWest.wasPressedThisFrame
                || gp.buttonNorth.wasPressedThisFrame || gp.leftShoulder.wasPressedThisFrame || gp.rightShoulder.wasPressedThisFrame
                || gp.startButton.wasPressedThisFrame || gp.selectButton.wasPressedThisFrame || gp.dpad.ReadValue().sqrMagnitude > 0.25f
                || gp.leftTrigger.ReadValue() > 0.4f || gp.rightTrigger.ReadValue() > 0.4f
                || gp.leftStick.ReadValue().sqrMagnitude > 0.25f || gp.rightStick.ReadValue().sqrMagnitude > 0.25f;
        }

        static CursorLockMode cursorAntes; static float cursorCambioEn;

        static bool TocoTeclado()
        {
            var kb = Keyboard.current; var ms = Mouse.current;
            if (kb != null && kb.anyKey.wasPressedThisFrame) return true;
            if (ms == null) return false;
            if (ms.leftButton.wasPressedThisFrame || ms.rightButton.wasPressedThisFrame) return true;
            // al abrir/cerrar un menú el cursor se suelta y salta: ese salto no es el jugador moviendo el mouse
            if (Cursor.lockState != cursorAntes) { cursorAntes = Cursor.lockState; cursorCambioEn = Time.unscaledTime; }
            if (Time.unscaledTime - cursorCambioEn < 0.5f) return false;
            return ms.delta.ReadValue().sqrMagnitude > 400f;
        }

        /// <summary>La tecla tal cual con teclado; con control, el botón que hace lo mismo.</summary>
        public static string Etiqueta(string tecla)
        {
            if (tecla == null || !UsandoMando) return tecla;
            bool ps = Gamepad.current is DualShockGamepad;
            switch (tecla)
            {
                case "E":   return ps ? "X" : "A";
                case "F":   return ps ? "Cuadrado" : "X";
                case "T":   return ps ? "Triángulo" : "Y";
                case "G":   return ps ? "Círculo" : "B";
                case "Q":   return ps ? "L2" : "LT";
                case "Tab": return ps ? "R1" : "RB";
                case "I":   return ps ? "Create" : "View";
                case "M":   return "↑";
                case "Esc": return ps ? "Círculo" : "B";
                default:    return tecla;
            }
        }
    }
}
