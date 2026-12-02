namespace MermaidSharp.Rendering.Options
{
    /// <summary>
    /// Represents the colors used to draw a diagram image, expressed as hexadecimal strings such as <c>#RRGGBB</c>.
    /// </summary>
    /// <remarks>
    /// The default values reproduce the colors of the Mermaid default theme.
    /// </remarks>
    public class RenderTheme
    {
        /// <summary>
        /// Gets or sets the color of the image background.
        /// </summary>
        public string BackgroundColor { get; set; } = "#FFFFFF";

        /// <summary>
        /// Gets or sets the fill color of node boxes and entity headers.
        /// </summary>
        public string NodeFillColor { get; set; } = "#ECECFF";

        /// <summary>
        /// Gets or sets the border color of node boxes.
        /// </summary>
        public string NodeBorderColor { get; set; } = "#9370DB";

        /// <summary>
        /// Gets or sets the fill color of odd attribute rows in entity-relationship diagrams.
        /// </summary>
        public string RowOddFillColor { get; set; } = "#FFFFFF";

        /// <summary>
        /// Gets or sets the fill color of even attribute rows in entity-relationship diagrams.
        /// </summary>
        public string RowEvenFillColor { get; set; } = "#F2F2F2";

        /// <summary>
        /// Gets or sets the color of links and markers.
        /// </summary>
        public string LineColor { get; set; } = "#333333";

        /// <summary>
        /// Gets or sets the color of the text.
        /// </summary>
        public string TextColor { get; set; } = "#333333";

        /// <summary>
        /// Gets or sets the background color drawn behind link labels.
        /// </summary>
        public string LabelBackgroundColor { get; set; } = "#E8E8E8";

        /// <summary>
        /// Gets or sets the fill color of groups such as class diagram namespaces.
        /// </summary>
        public string GroupFillColor { get; set; } = "#FFFFDE";

        /// <summary>
        /// Gets or sets the border color of groups such as class diagram namespaces.
        /// </summary>
        public string GroupBorderColor { get; set; } = "#AAAA33";
    }
}
