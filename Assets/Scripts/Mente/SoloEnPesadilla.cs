using UnityEngine;

namespace EstanDentro.Mente
{
    /// <summary>
    /// Lo que solo existe en la Pesadilla (o solo fuera de ella). MundoPesadilla lo prende y lo apaga.
    /// Lo que se puede recoger (la llave del 4°B) aparece en la Pesadilla y ya no se va: si el jugador sale de la
    /// Pesadilla sin tomarlo, sigue en el piso (GUION_MAESTRO §2.6; antes se podía quedar atrapado en la rectoría).
    /// </summary>
    public class SoloEnPesadilla : MonoBehaviour
    {
        public bool alReves;
        public bool SeQueda => !alReves && GetComponent<Colegio.Recogible>() != null;
    }
}
