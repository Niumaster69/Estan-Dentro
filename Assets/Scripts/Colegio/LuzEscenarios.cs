using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

namespace EstanDentro.Colegio
{
    /// <summary>
    /// Cambia la luz horneada del colegio (Editor/Colegio/LuzHorneada.cs): con los tubos encendidos se usa el escenario
    /// "Luz"; cuando llega el apagón el rebote se apaga junto con las luces y queda el de la luna ("Apagon").
    /// </summary>
    public class LuzEscenarios : MonoBehaviour
    {
        public float segundosApagar = 0.25f;

        IEnumerator Start()
        {
            var prv = ProbeReferenceVolume.instance;
            while (prv == null || !prv.isInitialized) { yield return null; prv = ProbeReferenceVolume.instance; }
            var apagon = Interaction.BlackoutEvent.Instance;
            prv.lightingScenario = apagon && apagon.IsBlackedOut ? "Apagon" : "Luz";
            if (apagon) apagon.OnBlackout += () => StartCoroutine(Apagar());
        }

        IEnumerator Apagar()
        {
            var prv = ProbeReferenceVolume.instance;
            for (float t = 0f; t < segundosApagar; t += Time.unscaledDeltaTime)
            {
                prv.BlendLightingScenario("Apagon", t / segundosApagar);
                yield return null;
            }
            prv.lightingScenario = "Apagon";
        }
    }
}
