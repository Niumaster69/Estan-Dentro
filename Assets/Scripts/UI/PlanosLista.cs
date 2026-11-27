using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using E = EstanDentro.Mente.EstadoMente.Estado;

namespace EstanDentro.UI
{
    /// <summary>
    /// Planos del tráiler (GUIA_TRAILERS.md §3). Cada plano mira hacia donde hay más espacio (MejorRumbo), nunca a la pared:
    /// paneos lentos, contrapicados, travellings cortos y dutch. El giro de la rectoría trae la Pesadilla a mitad de giro.
    /// El Observador se asoma solo 0,35 s, lejos y en sombra.
    /// </summary>
    public static class PlanosLista
    {
        static readonly Vector3 OJOS = new Vector3(0f, 1.55f, 0f);
        static Vector3 Dir(float y) => Quaternion.Euler(0f, y, 0f) * Vector3.forward;
        static float Libre(Vector3 p, float y) => Physics.Raycast(p, Dir(y), out var h, 40f, ~0, QueryTriggerInteraction.Ignore) ? h.distance : 40f;

        public static IEnumerable<IEnumerator> Todos(PlanosCine c)
        {
            Vector3 aula = PlanosCine.Punto("SpawnPoint_4b_desde_ducto", new Vector3(23.5f, 7.25f, 32.8f)) + OJOS;
            Vector3 rect = PlanosCine.Punto("SpawnPoint_rectoria_dentro", new Vector3(17.9f, 0f, 6f)) + OJOS;
            Vector3 pas = PlanosCine.Punto("Recuerdo_Pasillo4B", aula + new Vector3(0f, 0f, -4f)); pas.y = aula.y;
            Vector3 bucle = PlanosCine.Punto("Mejoras_BuclePasillo", pas + new Vector3(6f, 0f, 0f)); bucle.y = aula.y;
            float ba = PlanosCine.MejorRumbo(aula), bp = PlanosCine.MejorRumbo(pas), br = PlanosCine.MejorRumbo(rect), bb = PlanosCine.MejorRumbo(bucle);
            Vector3 bajo = aula - OJOS * 0.35f;

            // 1. Aula en calma: paneo lento a la altura de un niño sentado, hacia lo abierto
            yield return c.Plano("aula_paneo", bajo, new Vector3(4, ba - 35, 0), bajo, new Vector3(3, ba + 35, 0), 6f, 45f);
            // 2. Contrapicado: las lámparas y el techo, girando un poco
            yield return c.Plano("aula_techo", aula, new Vector3(-28, ba + 10, 5), aula, new Vector3(-40, ba + 35, -4), 4f, 42f);
            // 3. Travelling hacia adelante, despacio
            float la = Mathf.Min(2f, Libre(aula, ba) - 1f);
            yield return c.Plano("aula_travel", aula, new Vector3(4, ba, 0), aula + Dir(ba) * la, new Vector3(2, ba, 0), 5f, 50f);
            // 4. Pasillo en dutch, avanzando
            float lp = Mathf.Min(2f, Libre(pas, bp) - 1f);
            yield return c.Plano("pasillo_dutch", pas, new Vector3(0, bp, -12), pas + Dir(bp) * lp, new Vector3(2, bp + 4, 8), 5f, 55f);
            // 5. Rectoría en calma: paneo
            yield return c.Plano("rectoria", rect, new Vector3(16, br - 30, 0), rect, new Vector3(12, br + 15, 0), 4.5f, 45f);
            // 6. Giro en el eje y a mitad del giro entra la Pesadilla (texturas, color, efectos)
            yield return c.GiroConCambio("rectoria_giro_pesadilla", rect, new Vector3(12, br + 15, 0), new Vector3(8, br - 40, -14), 6f, E.Pesadilla);
            // 7. Pasillo en Pesadilla: avanza; al fondo el Observador 0,35 s en sombra
            Vector3 p0 = pas, p1 = pas + Dir(bp) * Mathf.Min(1.5f, lp);
            Vector3 fondo = pas + Dir(bp) * Mathf.Min(9f, Libre(pas, bp) - 1.5f); fondo.y -= 1.55f;
            c.Asomar(fondo, false);
            yield return c.Plano("pasillo_pes_a", p0, new Vector3(2, bp, 0), p1, new Vector3(2, bp, 0), 3f, 50f);
            c.Asomar(fondo, true);
            yield return c.Plano("pasillo_pes_obs", p1, new Vector3(2, bp, 0), p1 + Dir(bp) * 0.05f, new Vector3(2, bp + 1, 0), 0.35f, 50f);
            c.Asomar(fondo, false);
            yield return c.Plano("pasillo_pes_b", p1 + Dir(bp) * 0.05f, new Vector3(2, bp + 1, 0), p1 + Dir(bp) * 0.1f, new Vector3(5, bp - 25, 12), 1.2f, 50f);
            // 8. Bucle: giro desorientador que termina mirando a lo abierto
            yield return c.Plano("bucle_giro", bucle, new Vector3(0, bb - 140, 18), bucle, new Vector3(0, bb, -6), 4f, 60f);
            // 9. Aula en Pesadilla: el paneo del plano 1 al revés
            yield return c.Plano("aula_pes", bajo, new Vector3(3, ba + 35, 0), bajo, new Vector3(6, ba - 35, -5), 5f, 45f);
            yield return c.Estado(E.Normal, 2f);
            // 10. Respiro: el aula en calma, empuje mínimo
            yield return c.Plano("aula_final", aula, new Vector3(5, ba, 0), aula + Dir(ba) * 0.4f, new Vector3(5, ba, 0), 5f, 40f);
        }
    }
}
