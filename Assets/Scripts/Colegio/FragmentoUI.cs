using UnityEngine;
using UnityEngine.UI;

namespace EstanDentro.Colegio
{
    /// <summary>Un pedazo triangular de una foto de la pantalla (lo usa Deshacer). Vértices en píxeles, relativos al centro.</summary>
    public class FragmentoUI : MaskableGraphic
    {
        public Texture textura;
        public Vector2[] puntos = new Vector2[3];
        public Vector2[] uvs = new Vector2[3];

        public override Texture mainTexture => textura ? textura : s_WhiteTexture;

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            for (int i = 0; i < 3; i++) vh.AddVert(puntos[i], color, uvs[i]);
            vh.AddTriangle(0, 1, 2);
        }
    }
}
