using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasRenderer))]
public class RadarChartUI : MaskableGraphic
{
    [Header("基準50%を0.5とした比率（1.0超え・0未満も可）")]
    [SerializeField] private float[] ratios_ = new float[5] { 0.5f, 0.5f, 0.5f, 0.5f, 0.5f };

    [Header("描画の安全範囲（中心0〜はみ出し上限）")]
    [SerializeField] private float minRatio_ = 0.0f;
    [SerializeField] private float maxRatio_ = 1.5f;

    [Header("上が0度になるよう-90度")]
    [SerializeField] private float startAngleDeg_ = -90.0f;

    [Header("輪郭線（0なら塗りつぶしのみ）")]
    [SerializeField] private float outlineThickness_ = 0.0f;
    [SerializeField] private Color outlineColor_ = Color.white;

    public void SetRatios(float[] ratios)
    {
        if (ratios == null || ratios.Length != 5) return;

        for (int i = 0; i < 5; i++)
        {
            ratios_[i] = Mathf.Clamp(ratios[i], minRatio_, maxRatio_);
        }
        SetVerticesDirty();
    }

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();

        Rect rect = rectTransform.rect;
        float radius = Mathf.Min(rect.width, rect.height) * 0.5f;
        if (radius <= 0.0f) return;

        Vector2 center = rect.center;
        Color32 fillCol = color;

        // 中心頂点
        vh.AddVert(center, fillCol, Vector2.zero);

        Vector2[] outerPoints = new Vector2[5];
        for (int i = 0; i < 5; i++)
        {
            float rad = (startAngleDeg_ + i * 72.0f) * Mathf.Deg2Rad;
            float r = radius * Mathf.Clamp(ratios_[i], minRatio_, maxRatio_);
            outerPoints[i] = center + new Vector2(Mathf.Cos(rad), Mathf.Sin(rad)) * r;
            vh.AddVert(outerPoints[i], fillCol, Vector2.zero);
        }

        for (int i = 0; i < 5; i++)
        {
            int next = (i + 1) % 5;
            vh.AddTriangle(0, i + 1, next + 1);
        }

        if (outlineThickness_ > 0.0f)
        {
            Color32 lineCol = outlineColor_;
            for (int i = 0; i < 5; i++)
            {
                Vector2 a = outerPoints[i];
                Vector2 b = outerPoints[(i + 1) % 5];
                Vector2 dir = (b - a).normalized;
                Vector2 normal = new Vector2(-dir.y, dir.x) * (outlineThickness_ * 0.5f);

                int baseIndex = vh.currentVertCount;
                vh.AddVert(a - normal, lineCol, Vector2.zero);
                vh.AddVert(a + normal, lineCol, Vector2.zero);
                vh.AddVert(b + normal, lineCol, Vector2.zero);
                vh.AddVert(b - normal, lineCol, Vector2.zero);

                vh.AddTriangle(baseIndex, baseIndex + 1, baseIndex + 2);
                vh.AddTriangle(baseIndex, baseIndex + 2, baseIndex + 3);
            }
        }
    }
}