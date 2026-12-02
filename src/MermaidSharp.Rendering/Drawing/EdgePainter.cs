using SkiaSharp;
using System.Collections.Generic;

namespace MermaidSharp.Rendering.Drawing
{
    /// <summary>
    /// Draws the lines and labels of links.
    /// </summary>
    internal static class EdgePainter
    {
        private const float LabelPaddingX = 4f;
        private const float LabelPaddingY = 2f;

        /// <summary>
        /// Draws a path through the specified points.
        /// </summary>
        /// <param name="canvas">Canvas to draw on.</param>
        /// <param name="points">Points of the path.</param>
        /// <param name="paint">Paint used for the line.</param>
        public static void DrawPath(SKCanvas canvas, IReadOnlyList<SKPoint> points, SKPaint paint)
        {
            if (points.Count < 2)
            {
                return;
            }

            using (var builder = new SKPathBuilder())
            {
                builder.MoveTo(points[0]);
                for (var i = 1; i < points.Count; i++)
                {
                    builder.LineTo(points[i]);
                }

                using (var path = builder.Detach())
                {
                    canvas.DrawPath(path, paint);
                }
            }
        }

        /// <summary>
        /// Measures the area needed by a link label.
        /// </summary>
        /// <param name="context">Rendering context.</param>
        /// <param name="text">Label text.</param>
        /// <returns>The size of the label, or <see cref="SKSize.Empty"/> when the text is empty.</returns>
        public static SKSize MeasureLabel(RenderContext context, string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return SKSize.Empty;
            }

            return new SKSize(
                context.MeasureText(text, context.Font) + LabelPaddingX * 2,
                context.LineHeight + LabelPaddingY * 2);
        }

        /// <summary>
        /// Draws a link label on its background.
        /// </summary>
        /// <param name="canvas">Canvas to draw on.</param>
        /// <param name="context">Rendering context.</param>
        /// <param name="text">Label text. Nothing is drawn when it is empty.</param>
        /// <param name="center">Center of the label.</param>
        public static void DrawLabel(SKCanvas canvas, RenderContext context, string text, SKPoint center)
        {
            if (string.IsNullOrEmpty(text))
            {
                return;
            }

            var size = MeasureLabel(context, text);
            var rect = SKRect.Create(center.X - size.Width / 2, center.Y - size.Height / 2, size.Width, size.Height);
            canvas.DrawRect(rect, context.LabelBackgroundFill);
            context.DrawText(canvas, text, center.X, center.Y, SKTextAlign.Center, context.Font);
        }
    }
}
