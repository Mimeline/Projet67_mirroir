// Dégradé vertical sur un élément d'interface, par les couleurs de sommet.
// Utilise le shader UI/Default : aucune texture.
using UnityEngine;
using UnityEngine.UI;

namespace Project.UI
{
    public class UiGradient : BaseMeshEffect
    {
        public Color top = Color.white;
        public Color bottom = Color.black;

        public override void ModifyMesh(VertexHelper helper)
        {
            if (!IsActive()) return;
            if (helper.currentVertCount == 0) return;
            var vertex = new UIVertex();
            var rect = graphic.rectTransform.rect;
            for (var index = 0; index < helper.currentVertCount; index++)
            {
                helper.PopulateUIVertex(ref vertex, index);
                var height = Mathf.InverseLerp(
                    rect.yMin,
                    rect.yMax,
                    vertex.position.y);
                vertex.color = vertex.color * Color.Lerp(
                    bottom,
                    top,
                    height);
                helper.SetUIVertex(vertex, index);
            }
        }
    }
}
