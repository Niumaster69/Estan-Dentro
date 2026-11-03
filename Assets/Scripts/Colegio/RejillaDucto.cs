using UnityEngine;
using EstanDentro.Interaction;
using EstanDentro.UI;

namespace EstanDentro.Colegio
{
    /// <summary>Rejilla del techo: con destornillador se abre; la segunda vez se entra al ducto (escena aparte).</summary>
    public class RejillaDucto : Interactable
    {
        public string salida = "";
        public string salidaAlterna = "";
        public string requiereId = "destornillador";
        public bool abierta;

        [Header("Si lleva a otra escena")]
        public string escenaDestino = "";
        public string tipCarga = "";
        public string misionCompletada = "";
        [Tooltip("Dónde aparece Mateo al salir del ducto (PlayerSpawnPoint del colegio). Vacío = como antes (recarga).")]
        public string salidaEn = "";

        [Tooltip("Para alcanzarla, los ojos deben estar a menos de esto (m) de la rejilla (hay que subirse a algo)")]
        public float alcance = 1.3f;
        bool Alcanza { get { var c = Camera.main; return !c || Mathf.Abs(transform.position.y - c.transform.position.y) < alcance; } }

        public override string Accion => !Alcanza ? "Rejilla del techo (muy alta)" : abierta ? "Entrar al ducto" : "Quitar la rejilla";


        /// <summary>
        /// Lógica del recorrido (GUION_MAESTRO §2): del 4°B no se sale sin la mochila (sin ella no cabe nada más) y de la
        /// rectoría no se vuelve sin la llave del 4°B (es a lo que se fue).
        /// </summary>
        bool PuedeEntrar(Inventory.Inventory inv)
        {
            if (inv == null) return true;
            if (salidaEn == "rectoria_dentro" && !inv.TieneMochila)
            { ObjectiveHUD.Show("Primero la mochila. Sin ella no me cabe nada más.", 3f); return false; }
            if (salidaEn == "4b_desde_ducto" && !inv.HasItem("llave_4b"))
            { ObjectiveHUD.Show("Sin la llave del 4°B no tiene sentido volver. Tiene que estar aquí.", 3f); return false; }
            return true;
        }

        public override void Interact()
        {
            var inv = Inventory.Inventory.Instance;
            if (!Alcanza) { ObjectiveHUD.Show("Está muy alta. Tengo que subirme a algo.", 3f); return; }
            if (!abierta)
            {
                if (inv != null && !string.IsNullOrEmpty(requiereId) && !inv.Usar(requiereId))
                {
                    ObjectiveHUD.Show("Los tornillos no ceden… necesito un destornillador.", 2f);
                    return;
                }
                abierta = true;
                ObjectiveHUD.Show("Los tornillos ceden… la rejilla se cae. Arriba está oscuro.", 2.5f);
                // la rejilla cae (copia física) y el hueco queda para subir
                var cae = new GameObject(name + "_caida");
                cae.transform.SetPositionAndRotation(transform.position, transform.rotation);
                cae.transform.localScale = transform.lossyScale;
                var mf = GetComponent<MeshFilter>(); var mr = GetComponent<MeshRenderer>();
                if (mf && mr)
                {
                    cae.AddComponent<MeshFilter>().sharedMesh = mf.sharedMesh;
                    cae.AddComponent<MeshRenderer>().sharedMaterials = mr.sharedMaterials;
                    cae.AddComponent<MeshCollider>().convex = true;
                    var rb = cae.AddComponent<Rigidbody>(); rb.mass = 2f;
                    rb.AddTorque(Random.insideUnitSphere * 1.5f, ForceMode.Impulse);
                    mr.enabled = false;
                }
                return;
            }
            if (!string.IsNullOrEmpty(escenaDestino))
            {
                if (!PuedeEntrar(inv)) return;
                if (!string.IsNullOrEmpty(misionCompletada) && inv != null) inv.CompleteMission(misionCompletada);
                if (!string.IsNullOrEmpty(salidaEn)) ViajeDuctos.Entrar(salidaEn);       // ida y vuelta sin perder lo hecho
                else SceneTransition.LoadScene(escenaDestino, tip: tipCarga);
                return;
            }
            ObjectiveHUD.Show($"El ducto lleva hacia {salida}... (aún no se puede entrar)", 2f);
        }

    }
}
