namespace MermaidSharp.Rendering.Options
{
    /// <summary>
    /// Represents the settings used to render a diagram as a PNG or SVG image.
    /// </summary>
    public class RenderOptions
    {
        /// <summary>
        /// Default pixel density factor applied to PNG images.
        /// </summary>
        public const float DefaultScale = 2f;

        /// <summary>
        /// Default margin, in logical pixels, around the diagram.
        /// </summary>
        public const float DefaultPadding = 20f;

        /// <summary>
        /// Default font size, in logical pixels.
        /// </summary>
        public const float DefaultFontSize = 14f;

        /// <summary>
        /// Default font family, matching the Mermaid default font.
        /// </summary>
        public const string DefaultFontFamily = "Trebuchet MS";

        /// <summary>
        /// Gets or sets the pixel density factor applied to PNG images. A value of 2 doubles the width and height.
        /// </summary>
        public float Scale { get; set; } = DefaultScale;

        /// <summary>
        /// Gets or sets the margin, in logical pixels, around the diagram.
        /// </summary>
        public float Padding { get; set; } = DefaultPadding;

        /// <summary>
        /// Gets or sets the font family used for the text. A system default font is used when it is not installed.
        /// </summary>
        public string FontFamily { get; set; } = DefaultFontFamily;

        /// <summary>
        /// Gets or sets the font size, in logical pixels.
        /// </summary>
        public float FontSize { get; set; } = DefaultFontSize;

        /// <summary>
        /// Gets or sets the colors used to draw the diagram.
        /// </summary>
        public RenderTheme Theme { get; set; } = new RenderTheme();
    }
}
