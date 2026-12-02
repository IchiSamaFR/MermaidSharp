using SkiaSharp;

namespace MermaidSharp.Rendering.Drawing
{
    /// <summary>
    /// Draws the markers placed at the ends of links: arrows, triangles, diamonds and crow's feet.
    /// </summary>
    internal static class MarkerPainter
    {
        private const float ArrowLength = 10f;
        private const float ArrowHalfWidth = 5f;
        private const float TriangleLength = 14f;
        private const float TriangleHalfWidth = 8f;
        private const float DiamondLength = 18f;
        private const float DiamondHalfWidth = 6f;
        private const float BarHalfWidth = 7f;
        private const float CrowFootLength = 14f;
        private const float CrowFootHalfWidth = 8f;
        private const float CircleRadius = 5f;

        /// <summary>
        /// Distance from the node to the first bar of a crow's foot notation.
        /// </summary>
        public const float NearBarDistance = 6f;

        /// <summary>
        /// Distance from the node to the second bar of a crow's foot notation.
        /// </summary>
        public const float FarBarDistance = 12f;

        /// <summary>
        /// Distance from the node to the bar drawn after a crow's foot.
        /// </summary>
        public const float CrowFootBarDistance = 18f;

        /// <summary>
        /// Distance from the node to the center of a circle drawn after a bar.
        /// </summary>
        public const float BarCircleDistance = 16f;

        /// <summary>
        /// Distance from the node to the center of a circle drawn after a crow's foot.
        /// </summary>
        public const float CrowFootCircleDistance = 20f;

        /// <summary>
        /// Draws an open arrow pointing to the node.
        /// </summary>
        /// <param name="canvas">Canvas to draw on.</param>
        /// <param name="context">Rendering context.</param>
        /// <param name="end">End of the link.</param>
        public static void DrawArrow(SKCanvas canvas, RenderContext context, EdgeEnd end)
        {
            canvas.DrawLine(end.Origin, end.At(ArrowLength, ArrowHalfWidth), context.LinePaint);
            canvas.DrawLine(end.Origin, end.At(ArrowLength, -ArrowHalfWidth), context.LinePaint);
        }

        /// <summary>
        /// Draws a hollow triangle pointing to the node.
        /// </summary>
        /// <param name="canvas">Canvas to draw on.</param>
        /// <param name="context">Rendering context.</param>
        /// <param name="end">End of the link.</param>
        public static void DrawTriangle(SKCanvas canvas, RenderContext context, EdgeEnd end)
        {
            DrawPolygon(
                canvas,
                context,
                context.BackgroundFill,
                end.Origin,
                end.At(TriangleLength, TriangleHalfWidth),
                end.At(TriangleLength, -TriangleHalfWidth));
        }

        /// <summary>
        /// Draws a diamond touching the node.
        /// </summary>
        /// <param name="canvas">Canvas to draw on.</param>
        /// <param name="context">Rendering context.</param>
        /// <param name="end">End of the link.</param>
        /// <param name="filled">True to fill the diamond with the line color; false for a hollow diamond.</param>
        public static void DrawDiamond(SKCanvas canvas, RenderContext context, EdgeEnd end, bool filled)
        {
            using (var fill = new SKPaint
            {
                Color = filled ? context.LinePaint.Color : context.Background,
                Style = SKPaintStyle.Fill,
                IsAntialias = true
            })
            {
                DrawPolygon(
                    canvas,
                    context,
                    fill,
                    end.Origin,
                    end.At(DiamondLength / 2, DiamondHalfWidth),
                    end.At(DiamondLength),
                    end.At(DiamondLength / 2, -DiamondHalfWidth));
            }
        }

        /// <summary>
        /// Draws a bar across the link.
        /// </summary>
        /// <param name="canvas">Canvas to draw on.</param>
        /// <param name="context">Rendering context.</param>
        /// <param name="end">End of the link.</param>
        /// <param name="distance">Distance from the node to the bar.</param>
        public static void DrawBar(SKCanvas canvas, RenderContext context, EdgeEnd end, float distance)
        {
            canvas.DrawLine(end.At(distance, BarHalfWidth), end.At(distance, -BarHalfWidth), context.LinePaint);
        }

        /// <summary>
        /// Draws a hollow circle on the link.
        /// </summary>
        /// <param name="canvas">Canvas to draw on.</param>
        /// <param name="context">Rendering context.</param>
        /// <param name="end">End of the link.</param>
        /// <param name="distance">Distance from the node to the center of the circle.</param>
        public static void DrawCircle(SKCanvas canvas, RenderContext context, EdgeEnd end, float distance)
        {
            var center = end.At(distance);
            canvas.DrawCircle(center, CircleRadius, context.BackgroundFill);
            canvas.DrawCircle(center, CircleRadius, context.LinePaint);
        }

        /// <summary>
        /// Draws a crow's foot whose three prongs touch the node.
        /// </summary>
        /// <param name="canvas">Canvas to draw on.</param>
        /// <param name="context">Rendering context.</param>
        /// <param name="end">End of the link.</param>
        public static void DrawCrowFoot(SKCanvas canvas, RenderContext context, EdgeEnd end)
        {
            var junction = end.At(CrowFootLength);
            canvas.DrawLine(junction, end.At(0f, CrowFootHalfWidth), context.LinePaint);
            canvas.DrawLine(junction, end.Origin, context.LinePaint);
            canvas.DrawLine(junction, end.At(0f, -CrowFootHalfWidth), context.LinePaint);
        }

        private static void DrawPolygon(SKCanvas canvas, RenderContext context, SKPaint fill, params SKPoint[] points)
        {
            using (var builder = new SKPathBuilder())
            {
                builder.AddPoly(points, true);
                using (var path = builder.Detach())
                {
                    canvas.DrawPath(path, fill);
                    canvas.DrawPath(path, context.LinePaint);
                }
            }
        }
    }
}
