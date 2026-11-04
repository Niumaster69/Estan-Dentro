using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using UnityEngine.UI;

namespace EstanDentro.Colegio
{
    /// <summary>
    /// Efecto «deshacerse» del aula de música (GUION_MAESTRO §7.1). Una foto del aula se parte en pedazos: una línea que brilla
    /// como papel quemado baja por la pantalla y lo de arriba cae, gira, se encoge y se vuelve polvo y luz. Detrás ya está
    /// el hospital, borroso, que se enfoca al final. Nunca un fundido blanco.
    /// Uso: var d = Deshacer.Crear(foto); (cambiar la escena detrás) ; yield return d.Correr();
    /// </summary>
    public class Deshacer : MonoBehaviour
    {
        const int Columnas = 22, Filas = 13;
        const float SegLinea = 3.6f, SegEnfoque = 2.2f, Gravedad = -1100f;
        static readonly Color Brasa = new Color(1f, 0.72f, 0.38f), Luz = new Color(1f, 0.95f, 0.84f);

        class Pedazo { public RectTransform rt; public FragmentoUI g; public Vector2 pos, vel; public float giro, t = -1f, vida; public bool fuera; }
        class Mota { public RectTransform rt; public Image img; public Vector2 vel; public float t, vida, tam; }

        readonly List<Pedazo> pedazos = new List<Pedazo>();
        readonly List<Mota> motas = new List<Mota>();
        readonly List<RectTransform> brillo = new List<RectTransform>();
        RectTransform raiz; Sprite suave; Texture2D foto; Volume borroso; float fase;
        float W => Screen.width; float H => Screen.height;

        public static Deshacer Crear(Texture2D foto)
        {
            var go = new GameObject("Efecto_Deshacer");
            var cv = go.AddComponent<Canvas>(); cv.renderMode = RenderMode.ScreenSpaceOverlay; cv.sortingOrder = 175;   // sobre el final (170)
            var d = go.AddComponent<Deshacer>();
            d.foto = foto; d.raiz = (RectTransform)go.transform; d.fase = Random.value * 10f;
            d.suave = CrearSuave();
            d.Romper(); d.CrearBrillo(); d.CrearBorroso();
            return d;
        }

        static Sprite CrearSuave()
        {
            var tx = new Texture2D(32, 32, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            for (int y = 0; y < 32; y++) for (int x = 0; x < 32; x++)
            {
                float d = new Vector2(x - 15.5f, y - 15.5f).magnitude / 15.5f;
                tx.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Clamp01(1f - d) * Mathf.Clamp01(1f - d)));
            }
            tx.Apply();
            return Sprite.Create(tx, new Rect(0, 0, 32, 32), new Vector2(0.5f, 0.5f));
        }

        void Romper()
        {
            var p = new Vector2[Columnas + 1, Filas + 1];
            for (int i = 0; i <= Columnas; i++) for (int j = 0; j <= Filas; j++)
            {
                var v = new Vector2(i / (float)Columnas, j / (float)Filas);
                if (i > 0 && i < Columnas) v.x += Random.Range(-0.38f, 0.38f) / Columnas;
                if (j > 0 && j < Filas) v.y += Random.Range(-0.38f, 0.38f) / Filas;
                p[i, j] = v;
            }
            for (int i = 0; i < Columnas; i++) for (int j = 0; j < Filas; j++)
            {
                Vector2 a = p[i, j], b = p[i + 1, j], c = p[i + 1, j + 1], e = p[i, j + 1];
                if (Random.value < 0.5f) { Triangulo(a, b, c); Triangulo(a, c, e); }
                else { Triangulo(a, b, e); Triangulo(b, c, e); }
            }
        }

        void Triangulo(Vector2 a, Vector2 b, Vector2 c)
        {
            var go = new GameObject("Pedazo", typeof(RectTransform));
            var rt = (RectTransform)go.transform; rt.SetParent(raiz, false);
            rt.anchorMin = rt.anchorMax = Vector2.zero; rt.sizeDelta = Vector2.one;
            var centro = (a + b + c) / 3f; var px = new Vector2(W, H);
            rt.anchoredPosition = Vector2.Scale(centro, px);
            var g = go.AddComponent<FragmentoUI>(); g.raycastTarget = false; g.textura = foto;
            g.uvs = new[] { a, b, c };
            g.puntos = new[] { Vector2.Scale(a - centro, px), Vector2.Scale(b - centro, px), Vector2.Scale(c - centro, px) };
            pedazos.Add(new Pedazo { rt = rt, g = g, pos = rt.anchoredPosition });
        }

        void CrearBrillo()
        {
            const int n = 40;
            for (int k = 0; k < n; k++)
            {
                var go = new GameObject("Brillo", typeof(RectTransform));
                var rt = (RectTransform)go.transform; rt.SetParent(raiz, false);
                rt.anchorMin = rt.anchorMax = Vector2.zero; rt.sizeDelta = new Vector2(W / n * 2.6f, 46f);
                var img = go.AddComponent<Image>(); img.sprite = suave; img.raycastTarget = false; img.color = new Color(Brasa.r, Brasa.g, Brasa.b, 0f);
                brillo.Add(rt);
            }
        }

        void CrearBorroso()   // el hospital se ve borroso detrás de los pedazos
        {
            var go = new GameObject("Hospital_Borroso"); go.transform.SetParent(transform, false);
            borroso = go.AddComponent<Volume>(); borroso.isGlobal = true; borroso.priority = 9997f; borroso.weight = 1f;
            var perfil = ScriptableObject.CreateInstance<VolumeProfile>(); borroso.profile = perfil;
            var dof = perfil.Add<DepthOfField>(true);
            dof.focusMode.value = DepthOfFieldMode.Manual;
            dof.nearFocusStart.value = 0f; dof.nearFocusEnd.value = 40f;
            var bloom = perfil.Add<Bloom>(true); bloom.intensity.value = 0.6f;
        }

        /// <summary>Altura de la línea (en píxeles) en la columna x: baja ondulada, como un borde que se quema.</summary>
        float Linea(float x, float u)
        {
            float baseY = Mathf.Lerp(H * 1.08f, -H * 0.08f, Mathf.SmoothStep(0f, 1f, u));
            return baseY + Mathf.Sin(x * 0.009f + fase + u * 5f) * H * 0.035f + Mathf.Sin(x * 0.023f - fase * 1.7f) * H * 0.015f;
        }

        public IEnumerator Correr()
        {
            yield return new WaitForSeconds(0.35f);   // un instante quieto: la grieta aparece
            for (float t = 0f; t < SegLinea || Vivos(); t += Time.deltaTime)
            {
                float u = Mathf.Clamp01(t / SegLinea);
                MoverBrillo(u);
                foreach (var p in pedazos) MoverPedazo(p, u);
                MoverMotas();
                yield return null;
            }
            foreach (var b in brillo) b.gameObject.SetActive(false);
            for (float t = 0f; t < SegEnfoque || motas.Count > 0; t += Time.deltaTime)   // los últimos destellos y se enfoca
            {
                borroso.weight = 1f - Mathf.SmoothStep(0f, 1f, t / SegEnfoque);
                MoverMotas();
                yield return null;
            }
            Destroy(foto); Destroy(gameObject);
        }

        bool Vivos() { foreach (var p in pedazos) if (!p.fuera) return true; return false; }

        void MoverBrillo(float u)
        {
            float paso = W / brillo.Count, apagar = Mathf.Clamp01((1f - u) * 6f);
            for (int k = 0; k < brillo.Count; k++)
            {
                float x = (k + 0.5f) * paso;
                brillo[k].anchoredPosition = new Vector2(x, Linea(x, u));
                float a = (0.55f + 0.35f * Mathf.PerlinNoise(k * 0.4f, Time.time * 3f)) * apagar;
                brillo[k].GetComponent<Image>().color = new Color(Brasa.r, Brasa.g, Brasa.b, a);
            }
        }

        void MoverPedazo(Pedazo p, float u)
        {
            if (p.fuera) return;
            float dt = Time.deltaTime, borde = Linea(p.pos.x, u);
            if (p.t < 0f)
            {
                float cerca = borde - p.pos.y;   // positivo: la línea todavía está arriba; cero o menos: ya pasó
                if (cerca < H * 0.05f && cerca > 0f) p.rt.anchoredPosition = p.pos + Random.insideUnitCircle * 2.5f;   // tiembla antes de soltarse
                if (cerca > 0f) return;
                p.t = 0f; p.vida = Random.Range(1.1f, 1.9f);
                p.vel = new Vector2(Random.Range(-90f, 90f), Random.Range(40f, 160f)); p.giro = Random.Range(-220f, 220f);
                for (int k = 0; k < 3; k++) Mota_(p.pos, true);
            }
            p.t += dt; p.vel.y += Gravedad * dt * 0.5f; p.pos += p.vel * dt;
            float k01 = Mathf.Clamp01(p.t / p.vida);
            p.rt.anchoredPosition = p.pos;
            p.rt.localRotation = Quaternion.Euler(0f, 0f, p.giro * p.t);
            p.rt.localScale = Vector3.one * (1f - k01 * k01);
            var c = Color.Lerp(Color.white, Luz, Mathf.Clamp01(k01 * 2f)); c.a = 1f - Mathf.SmoothStep(0.55f, 1f, k01);
            p.g.color = c;
            if (Random.value < dt * 10f) Mota_(p.pos, false);   // va soltando polvo mientras cae
            if (k01 >= 1f || p.pos.y < -H * 0.2f) { p.fuera = true; p.rt.gameObject.SetActive(false); }
        }

        void Mota_(Vector2 pos, bool chispa)
        {
            if (motas.Count > 700) return;
            var go = new GameObject("Mota", typeof(RectTransform));
            var rt = (RectTransform)go.transform; rt.SetParent(raiz, false);
            rt.anchorMin = rt.anchorMax = Vector2.zero;
            var img = go.AddComponent<Image>(); img.sprite = suave; img.raycastTarget = false;
            var m = new Mota { rt = rt, img = img, t = 0f, vida = Random.Range(1.2f, 2.6f), tam = chispa ? Random.Range(8f, 16f) : Random.Range(3f, 7f) };
            m.vel = new Vector2(Random.Range(-30f, 30f), Random.Range(15f, chispa ? 120f : 55f));
            rt.anchoredPosition = pos + Random.insideUnitCircle * 20f;
            img.color = chispa ? Brasa : Luz;
            motas.Add(m);
        }

        void MoverMotas()
        {
            float dt = Time.deltaTime;
            for (int i = motas.Count - 1; i >= 0; i--)
            {
                var m = motas[i]; m.t += dt;
                float k = m.t / m.vida;
                if (k >= 1f) { Destroy(m.rt.gameObject); motas.RemoveAt(i); continue; }
                m.vel.x += Mathf.Sin(m.t * 3f + i) * 12f * dt;
                m.rt.anchoredPosition += m.vel * dt;
                m.rt.sizeDelta = Vector2.one * m.tam * (1f + k);
                var c = m.img.color; c.a = Mathf.Sin(Mathf.PI * Mathf.Min(1f, k * 1.3f)) * 0.9f; m.img.color = c;
            }
        }
    }
}
