using MermaidSharp.Rendering.Options;
using SkiaSharp;
using System;

namespace MermaidSharp.Rendering.Drawing
{
    /// <summary>
    /// Holds the validated settings, colors and fonts shared by the drawing operations of one rendering.
    /// </summary>
    internal sealed class RenderContext : IDisposable
    {
        private const float TitleFontRatio = 1.3f;
        private const float LineHeightRatio = 1.3f;
        private const float LineWidth = 1f;

        private readonly SKTypeface _regularTypeface;
        private readonly SKTypeface _boldTypeface;

        /// <summary>
        /// Gets the validated rendering settings.
        /// </summary>
        public RenderOptions Options { get; }

        /// <summary>
        /// Gets the font used for regular text.
        /// </summary>
        public SKFont Font { get; }

        /// <summary>
        /// Gets the font used for headers.
        /// </summary>
        public SKFont BoldFont { get; }

        /// <summary>
        /// Gets the font used for the diagram title.
        /// </summary>
        public SKFont TitleFont { get; }

        /// <summary>
        /// Gets the height of one line of regular text.
        /// </summary>
        public float LineHeight { get; }

        /// <summary>
        /// Gets the image background color.
        /// </summary>
        public SKColor Background { get; }

        /// <summary>
        /// Gets the paint used for text.
        /// </summary>
        public SKPaint TextPaint { get; }

        /// <summary>
        /// Gets the paint used for links and markers.
        /// </summary>
        public SKPaint LinePaint { get; }

        /// <summary>
        /// Gets the paint used for dashed links.
        /// </summary>
        public SKPaint DashedLinePaint { get; }

        /// <summary>
        /// Gets the paint used to fill shapes with the background color.
        /// </summary>
        public SKPaint BackgroundFill { get; }

        /// <summary>
        /// Gets the paint used to fill node boxes.
        /// </summary>
        public SKPaint NodeFill { get; }

        /// <summary>
        /// Gets the paint used for node borders.
        /// </summary>
        public SKPaint NodeBorder { get; }

        /// <summary>
        /// Gets the paint used to fill odd attribute rows.
        /// </summary>
        public SKPaint RowOddFill { get; }

        /// <summary>
        /// Gets the paint used to fill even attribute rows.
        /// </summary>
        public SKPaint RowEvenFill { get; }

        /// <summary>
        /// Gets the paint used behind link labels.
        /// </summary>
        public SKPaint LabelBackgroundFill { get; }

        /// <summary>
        /// Gets the paint used to fill groups.
        /// </summary>
        public SKPaint GroupFill { get; }

        /// <summary>
        /// Gets the paint used for group borders.
        /// </summary>
        public SKPaint GroupBorder { get; }

        /// <summary>
        /// Initializes a new instance of the <see cref="RenderContext"/> class from the specified settings.
        /// </summary>
        /// <param name="options">Rendering settings. Default settings are used when null.</param>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Thrown when the scale, the font size or the padding is not valid.
        /// </exception>
        /// <exception cref="ArgumentException">Thrown when a theme color is not a valid color.</exception>
        public RenderContext(RenderOptions options)
        {
            Options = Validate(options ?? new RenderOptions());
            var theme = Options.Theme ?? new RenderTheme();

            _regularTypeface = LoadTypeface(Options.FontFamily, SKFontStyle.Normal);
            _boldTypeface = LoadTypeface(Options.FontFamily, SKFontStyle.Bold);
            Font = CreateFont(_regularTypeface, Options.FontSize);
            BoldFont = CreateFont(_boldTypeface, Options.FontSize);
            TitleFont = CreateFont(_boldTypeface, Options.FontSize * TitleFontRatio);
            LineHeight = Options.FontSize * LineHeightRatio;

            Background = ParseColor(theme.BackgroundColor, nameof(RenderTheme.BackgroundColor));
            TextPaint = CreateFill(ParseColor(theme.TextColor, nameof(RenderTheme.TextColor)));
            var lineColor = ParseColor(theme.LineColor, nameof(RenderTheme.LineColor));
            LinePaint = CreateStroke(lineColor);
            DashedLinePaint = CreateStroke(lineColor);
            DashedLinePaint.PathEffect = SKPathEffect.CreateDash(new[] { 6f, 4f }, 0f);
            BackgroundFill = CreateFill(Background);
            NodeFill = CreateFill(ParseColor(theme.NodeFillColor, nameof(RenderTheme.NodeFillColor)));
            NodeBorder = CreateStroke(ParseColor(theme.NodeBorderColor, nameof(RenderTheme.NodeBorderColor)));
            RowOddFill = CreateFill(ParseColor(theme.RowOddFillColor, nameof(RenderTheme.RowOddFillColor)));
            RowEvenFill = CreateFill(ParseColor(theme.RowEvenFillColor, nameof(RenderTheme.RowEvenFillColor)));
            LabelBackgroundFill = CreateFill(
                ParseColor(theme.LabelBackgroundColor, nameof(RenderTheme.LabelBackgroundColor)));
            GroupFill = CreateFill(ParseColor(theme.GroupFillColor, nameof(RenderTheme.GroupFillColor)));
            GroupBorder = CreateStroke(ParseColor(theme.GroupBorderColor, nameof(RenderTheme.GroupBorderColor)));
        }

        /// <summary>
        /// Measures the width of a text drawn with the specified font.
        /// </summary>
        /// <param name="text">Text to measure. A null value has a width of zero.</param>
        /// <param name="font">Font used to draw the text.</param>
        /// <returns>The width of the text, in logical pixels.</returns>
        public float MeasureText(string text, SKFont font)
        {
            return string.IsNullOrEmpty(text) ? 0f : font.MeasureText(text);
        }

        /// <summary>
        /// Draws a text vertically centered on a baseline computed from the specified center.
        /// </summary>
        /// <param name="canvas">Canvas to draw on.</param>
        /// <param name="text">Text to draw. Nothing is drawn when it is empty.</param>
        /// <param name="x">Horizontal anchor of the text.</param>
        /// <param name="centerY">Vertical center of the text.</param>
        /// <param name="align">Horizontal alignment relative to the anchor.</param>
        /// <param name="font">Font used to draw the text.</param>
        public void DrawText(SKCanvas canvas, string text, float x, float centerY, SKTextAlign align, SKFont font)
        {
            if (string.IsNullOrEmpty(text))
            {
                return;
            }

            var metrics = font.Metrics;
            var baseline = centerY - (metrics.Ascent + metrics.Descent) / 2f;
            canvas.DrawText(text, x, baseline, align, font, TextPaint);
        }

        /// <summary>
        /// Releases the fonts and paints created for the rendering.
        /// </summary>
        public void Dispose()
        {
            Font.Dispose();
            BoldFont.Dispose();
            TitleFont.Dispose();
            TextPaint.Dispose();
            LinePaint.Dispose();
            DashedLinePaint.Dispose();
            BackgroundFill.Dispose();
            NodeFill.Dispose();
            NodeBorder.Dispose();
            RowOddFill.Dispose();
            RowEvenFill.Dispose();
            LabelBackgroundFill.Dispose();
            GroupFill.Dispose();
            GroupBorder.Dispose();
            _regularTypeface.Dispose();
            _boldTypeface.Dispose();
        }

        private static RenderOptions Validate(RenderOptions options)
        {
            if (options.Scale <= 0f || float.IsNaN(options.Scale) || float.IsInfinity(options.Scale))
            {
                throw new ArgumentOutOfRangeException(nameof(options), options.Scale, "The scale must be positive.");
            }

            if (options.FontSize <= 0f || float.IsNaN(options.FontSize) || float.IsInfinity(options.FontSize))
            {
                throw new ArgumentOutOfRangeException(
                    nameof(options), options.FontSize, "The font size must be positive.");
            }

            if (options.Padding < 0f || float.IsNaN(options.Padding) || float.IsInfinity(options.Padding))
            {
                throw new ArgumentOutOfRangeException(
                    nameof(options), options.Padding, "The padding cannot be negative.");
            }

            return options;
        }

        private static SKTypeface LoadTypeface(string family, SKFontStyle style)
        {
            var typeface = string.IsNullOrWhiteSpace(family)
                ? null
                : SKFontManager.Default.MatchFamily(family, style);

            return typeface
                ?? SKFontManager.Default.MatchFamily(null, style)
                ?? SKTypeface.CreateDefault();
        }

        private static SKFont CreateFont(SKTypeface typeface, float size)
        {
            return new SKFont(typeface, size)
            {
                Edging = SKFontEdging.Antialias,
                Subpixel = true
            };
        }

        private static SKColor ParseColor(string value, string propertyName)
        {
            SKColor color;
            if (string.IsNullOrWhiteSpace(value) || !SKColor.TryParse(value, out color))
            {
                throw new ArgumentException(
                    $"The theme color '{propertyName}' has the invalid value '{value}'.", nameof(RenderOptions.Theme));
            }

            return color;
        }

        private static SKPaint CreateFill(SKColor color)
        {
            return new SKPaint { Color = color, Style = SKPaintStyle.Fill, IsAntialias = true };
        }

        private static SKPaint CreateStroke(SKColor color)
        {
            return new SKPaint
            {
                Color = color,
                Style = SKPaintStyle.Stroke,
                StrokeWidth = LineWidth,
                IsAntialias = true
            };
        }
    }
}
