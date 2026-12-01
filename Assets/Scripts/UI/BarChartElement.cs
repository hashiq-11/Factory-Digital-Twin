using UnityEngine;
using UnityEngine.UIElements;

namespace FactoryDigitalTwin.UI
{
    /// <summary>
    /// Renders a vertical zone-output bar chart with horizontal gridlines using Painter2D.
    /// </summary>
    [UxmlElement]
    public sealed partial class BarChartElement : VisualElement
    {
        private float[] _values = { 920f, 650f, 520f, 360f };
        private float _maxValue = 1000f;

        private static readonly Color BarColor = new Color(0.24f, 0.62f, 0.96f);

        public BarChartElement()
        {
            generateVisualContent += OnGenerateVisualContent;
        }

        public void SetValues(float[] values, float maxValue = 1000f)
        {
            _values = values ?? System.Array.Empty<float>();
            _maxValue = Mathf.Max(1f, maxValue);
            MarkDirtyRepaint();
        }

        private void OnGenerateVisualContent(MeshGenerationContext ctx)
        {
            float w = contentRect.width;
            float h = contentRect.height;
            if (w < 16f || h < 16f || _values == null || _values.Length == 0) return;

            var painter = ctx.painter2D;
            TwinUiHelpers.DrawHorizontalGrid(painter, w, h);

            // Bars
            int count = _values.Length;
            float slotW = w / count;
            float barW = slotW * 0.52f;
            painter.fillColor = BarColor;

            for (int i = 0; i < count; i++)
            {
                float norm = Mathf.Clamp01(_values[i] / _maxValue);
                float barH = norm * (h - 4f);
                float x = i * slotW + (slotW - barW) * 0.5f;
                float y = h - barH;

                painter.BeginPath();
                painter.MoveTo(new Vector2(x, h));
                painter.LineTo(new Vector2(x, y));
                painter.LineTo(new Vector2(x + barW, y));
                painter.LineTo(new Vector2(x + barW, h));
                painter.ClosePath();
                painter.Fill();
            }
        }
    }
}
