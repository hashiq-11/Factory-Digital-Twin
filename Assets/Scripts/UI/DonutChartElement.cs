using UnityEngine;
using UnityEngine.UIElements;

namespace FactoryDigitalTwin.UI
{
    /// <summary>
    /// Renders a multi-segment machine status donut ring using UI Toolkit Painter2D.
    /// </summary>
    [UxmlElement]
    public sealed partial class DonutChartElement : VisualElement
    {
        private int _running = 16;
        private int _idle = 2;
        private int _fault = 2;
        private int _offline = 2;

        private static readonly Color RunningColor = new Color(0.22f, 0.80f, 0.35f);
        private static readonly Color IdleColor = new Color(0.96f, 0.69f, 0.14f);
        private static readonly Color FaultColor = new Color(0.91f, 0.30f, 0.24f);
        private static readonly Color OfflineColor = new Color(0.55f, 0.59f, 0.65f);

        public DonutChartElement()
        {
            generateVisualContent += OnGenerateVisualContent;
        }

        public void SetData(int running, int idle, int fault, int offline)
        {
            _running = Mathf.Max(0, running);
            _idle = Mathf.Max(0, idle);
            _fault = Mathf.Max(0, fault);
            _offline = Mathf.Max(0, offline);
            MarkDirtyRepaint();
        }

        private void OnGenerateVisualContent(MeshGenerationContext ctx)
        {
            float w = contentRect.width;
            float h = contentRect.height;
            if (w < 8f || h < 8f) return;

            int total = _running + _idle + _fault + _offline;
            if (total <= 0) return;

            var painter = ctx.painter2D;
            Vector2 center = new Vector2(w * 0.5f, h * 0.5f);
            float thickness = Mathf.Min(w, h) * 0.18f;
            float radius = (Mathf.Min(w, h) * 0.5f) - thickness * 0.6f;

            painter.lineWidth = thickness;
            painter.lineCap = LineCap.Butt;

            float startAngle = -90f;
            DrawSegment(painter, center, radius, ref startAngle, _running, total, RunningColor);
            DrawSegment(painter, center, radius, ref startAngle, _idle, total, IdleColor);
            DrawSegment(painter, center, radius, ref startAngle, _fault, total, FaultColor);
            DrawSegment(painter, center, radius, ref startAngle, _offline, total, OfflineColor);
        }

        private static void DrawSegment(Painter2D painter, Vector2 center, float radius, ref float startDeg, int count, int total, Color color)
        {
            if (count <= 0) return;
            float sweep = (count / (float)total) * 360f;
            float endDeg = startDeg + sweep;

            painter.strokeColor = color;
            painter.BeginPath();
            painter.Arc(center, radius, Angle.Degrees(startDeg), Angle.Degrees(endDeg - 1.5f), ArcDirection.Clockwise);
            painter.Stroke();

            startDeg = endDeg;
        }
    }
}
