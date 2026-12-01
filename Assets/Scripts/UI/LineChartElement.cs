using UnityEngine;
using UnityEngine.UIElements;

namespace FactoryDigitalTwin.UI
{
    /// <summary>
    /// Renders an area + line trend chart (with optional data-point nodes) using Painter2D.
    /// </summary>
    [UxmlElement]
    public sealed partial class LineChartElement : VisualElement
    {
        private float[] _points = { 620f, 760f, 830f, 910f, 970f, 1060f, 1150f };
        private float _maxValue = 1250f;
        private bool _showNodes = true;

        private static readonly Color LineColor = new Color(0.28f, 0.68f, 0.98f);
        private static readonly Color FillTopColor = new Color(0.24f, 0.62f, 0.96f, 0.18f);
        private static readonly Color FillBottomColor = new Color(0.24f, 0.62f, 0.96f, 0.01f);

        public LineChartElement()
        {
            generateVisualContent += OnGenerateVisualContent;
        }

        public void SetData(float[] points, float maxValue, bool showNodes = true)
        {
            _points = points ?? System.Array.Empty<float>();
            _maxValue = Mathf.Max(1f, maxValue);
            _showNodes = showNodes;
            MarkDirtyRepaint();
        }

        private void OnGenerateVisualContent(MeshGenerationContext ctx)
        {
            float w = contentRect.width;
            float h = contentRect.height;
            if (w < 16f || h < 16f || _points == null || _points.Length < 2) return;

            var painter = ctx.painter2D;

            if (_showNodes)
                TwinUiHelpers.DrawHorizontalGrid(painter, w, h);

            int n = _points.Length;
            float stepX = w / (n - 1);

            // Area fill
            painter.fillGradient = FillGradient.MakeLinearGradient(
                FillTopColor,
                FillBottomColor,
                new Vector2(0f, 0f),
                new Vector2(0f, h),
                AddressMode.Clamp);

            painter.BeginPath();
            painter.MoveTo(new Vector2(0f, h));
            for (int i = 0; i < n; i++) painter.LineTo(GetChartPoint(i, stepX, h));
            painter.LineTo(new Vector2(w, h));
            painter.ClosePath();
            painter.Fill();

            // Line stroke
            painter.strokeColor = LineColor;
            painter.lineWidth = 2.2f;
            painter.lineJoin = LineJoin.Round;
            painter.BeginPath();
            for (int i = 0; i < n; i++)
            {
                Vector2 pt = GetChartPoint(i, stepX, h);
                if (i == 0) painter.MoveTo(pt);
                else painter.LineTo(pt);
            }
            painter.Stroke();

            // Nodes
            if (_showNodes)
            {
                for (int i = 0; i < n; i++)
                {
                    painter.fillColor = Color.white;
                    painter.strokeColor = LineColor;
                    painter.lineWidth = 1.8f;
                    painter.BeginPath();
                    painter.Arc(GetChartPoint(i, stepX, h), 3.5f, Angle.Degrees(0f), Angle.Degrees(360f), ArcDirection.Clockwise);
                    painter.Fill();
                    painter.Stroke();
                }
            }
        }

        private Vector2 GetChartPoint(int index, float stepX, float height)
        {
            float normalized = Mathf.Clamp01(_points[index] / _maxValue);
            float x = index * stepX;
            float y = height - normalized * (height - 6f) - 3f;
            return new Vector2(x, y);
        }
    }
}
