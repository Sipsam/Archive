using UnityEngine;
using UnityEngine.UI;

namespace TwinEdge.Presentation
{
    internal sealed class CrosshairDot : Graphic
    {
        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            const int sides = 12;
            float radius = GetPixelAdjustedRect().width * .5f;
            mesh.AddVert(Vector3.zero, color, Vector2.zero);
            for (int i = 0; i < sides; i++)
            {
                float angle = i * (2 * Mathf.PI / sides);
                var direction = new Vector2(Mathf.Sin(angle), Mathf.Cos(angle));
                mesh.AddVert(direction * (radius * .68f), color, Vector2.zero);
                mesh.AddVert(direction * radius, PresentationTheme.Background, Vector2.zero);
            }
            for (int i = 0; i < sides; i++)
            {
                int inner = 1 + i * 2;
                int nextInner = 1 + ((i + 1) % sides) * 2;
                mesh.AddTriangle(0, inner, nextInner);
                mesh.AddTriangle(inner, inner + 1, nextInner);
                mesh.AddTriangle(inner + 1, nextInner + 1, nextInner);
            }
        }
    }
}
