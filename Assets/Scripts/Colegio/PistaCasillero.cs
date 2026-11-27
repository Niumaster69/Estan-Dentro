namespace EstanDentro.Colegio
{
    /// <summary>
    /// La clave del casillero (142) sale de la tarea: «ejercicios, pág. 142» (cuaderno del prólogo y pizarra del 4°B).
    /// Al leerla queda anotada en el cuaderno, y al mirar el candado de tres números Mateo lo relaciona.
    /// </summary>
    public static class PistaCasillero
    {
        public const string Titulo = "La tarea: pág. 142";

        public static void Anotar()
        {
            var inv = Inventory.Inventory.Instance;
            if (inv == null || inv.YaLeida(Titulo)) return;
            inv.RegisterNote(Titulo, "En la pizarra: «17 de mayo. Tarea: ejercicios, pág. 142».\nLo mismo que tenía en mi cuaderno.\n\nTres números… ¿la clave de algo?");
            UI.ObjectiveHUD.Notify("Lo anoto en el cuaderno: 142.", 3f);
        }

        /// <summary>Al acercarse a un candado: si es el del casillero, Mateo piensa en voz alta.</summary>
        public static void AlMirarCandado(int[] clave)
        {
            if (clave == null || clave.Length != 3 || clave[0] != 1 || clave[1] != 4 || clave[2] != 2) return;
            var inv = Inventory.Inventory.Instance;
            bool sabe = inv != null && inv.YaLeida(Titulo);
            UI.ObjectiveHUD.Notify(sabe ? "Tres números… ¿el 142 de la tarea?" : "Tres números. Tiene que estar escrito en algún lado del salón.", 4f);
        }
    }
}
