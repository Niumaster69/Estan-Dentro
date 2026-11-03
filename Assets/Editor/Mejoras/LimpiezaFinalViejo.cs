using System.Linq;
using UnityEditor;
using UnityEngine;

namespace EstanDentro.EditorMejoras
{
    /// <summary>
    /// Quita lo que quedó del final viejo y no tiene lógica en la ruta nueva (GUION_MAESTRO §2):
    ///   · el candado 1705 de la puerta de la rectoría (su pista estaba afuera de la puerta que abría): la puerta queda
    ///     «cerrada por fuera» — Mateo llega y se va por el ducto;
    ///   · la hoja «el día que cumpliste dieciséis» (era la pista de ese candado);
    ///   · la pata de cabra (en un cuarto al que no se puede entrar);
    ///   · el punto de aparición "salas_finales" del final viejo.
    /// </summary>
    public static class LimpiezaFinalViejo
    {
        public static void Aplicar()
        {
            int n = 0;
            foreach (var cl in Object.FindObjectsByType<Interaction.CombinationLock>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                var so = new SerializedObject(cl);
                var cod = so.FindProperty("correctCode");
                if (cod == null || cod.arraySize != 4) continue;
                string c = string.Concat(Enumerable.Range(0, 4).Select(i => cod.GetArrayElementAtIndex(i).intValue));
                if (c != "1705") continue;
                var puerta = cl.GetComponent<Interaction.LockedDoor>();
                if (puerta)
                {
                    var sp = new SerializedObject(puerta);
                    sp.FindProperty("integratedLock").objectReferenceValue = null;
                    sp.FindProperty("lockedHudMessage").stringValue = "Cerrada por fuera. Por aquí no se sale.";
                    sp.ApplyModifiedPropertiesWithoutUndo();
                }
                foreach (var cv in cl.GetComponentsInChildren<Colegio.CandadoVisual>(true)) Object.DestroyImmediate(cv.gameObject);
                Object.DestroyImmediate(cl);
                n++;
            }
            foreach (var nota in Object.FindObjectsByType<Interaction.Note>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                var t = new SerializedObject(nota).FindProperty("noteText");
                if (t != null && t.stringValue.Contains("dieciséis")) { Object.DestroyImmediate(nota.gameObject); n++; }
            }
            foreach (var r in Object.FindObjectsByType<Colegio.Recogible>(FindObjectsInactive.Include, FindObjectsSortMode.None).Where(r => r.itemId == "pata_de_cabra").ToList())
            { Object.DestroyImmediate(r.gameObject); n++; }
            foreach (var s in Object.FindObjectsByType<Player.PlayerSpawnPoint>(FindObjectsInactive.Include, FindObjectsSortMode.None).Where(s => s.Id == "salas_finales").ToList())
            { Object.DestroyImmediate(s.gameObject); n++; }
            Debug.Log($"[Limpieza] {n} cosas del final viejo quitadas (candado 1705, hoja, pata de cabra, spawn)");
        }
    }
}
