using UnityEngine;
using UnityEngine.UIElements;

namespace FactoryDigitalTwin.UI
{
    /// <summary>
    /// Shared UI Toolkit and Painter2D helpers to avoid duplicating label and grid drawing logic.
    /// </summary>
    internal static class TwinUiHelpers
    {
        private static readonly Color GridColor = new Color(1f, 1f, 1f, 0.08f);

        public static void SetText(Label label, string text)
        {
            if (label != null) label.text = text;
        }

        public static void DrawHorizontalGrid(Painter2D painter, float width, float height, int rows = 4)
        {
            painter.strokeColor = GridColor;
            painter.lineWidth = 1f;
            for (int i = 0; i <= rows; i++)
            {
                float y = height * (i / (float)rows);
                painter.BeginPath();
                painter.MoveTo(new Vector2(0f, y));
                painter.LineTo(new Vector2(width, y));
                painter.Stroke();
            }
        }
    }
}
