using UnityEngine;
using UnityEngine.UI;

namespace BabyCryLM
{
    public class GradientBackground : MaskableGraphic
    {
        public Color top = UiTheme.BgTop;
        public Color bottom = UiTheme.BgBottom;

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            Rect r = GetPixelAdjustedRect();
            var v = new UIVertex[4];
            v[0].position = new Vector3(r.xMin, r.yMin);
            v[1].position = new Vector3(r.xMin, r.yMax);
            v[2].position = new Vector3(r.xMax, r.yMax);
            v[3].position = new Vector3(r.xMax, r.yMin);
            v[0].color = v[3].color = bottom;
            v[1].color = v[2].color = top;
            for (int i = 0; i < 4; i++) vh.AddVert(v[i]);
            vh.AddTriangle(0, 1, 2);
            vh.AddTriangle(0, 2, 3);
        }
    }
}