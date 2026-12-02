using SkiaSharp;
using System.Collections.Generic;

namespace MermaidSharp.Rendering.Layout
{
    /// <summary>
    /// Represents the computed path of a link, from the border of its source node to the border of its target node.
    /// </summary>
    internal sealed class EdgeRoute
    {
        /// <summary>
        /// Gets the points of the path, ordered from the source node to the target node.
        /// </summary>
        public IReadOnlyList<SKPoint> Points { get; }

        /// <summary>
        /// Gets the center of the label, or null when the link has no label.
        /// </summary>
        public SKPoint? LabelCenter { get; }

        /// <summary>
        /// Initializes a new instance of the <see cref="EdgeRoute"/> class.
        /// </summary>
        /// <param name="points">Points of the path, ordered from the source node to the target node.</param>
        /// <param name="labelCenter">Center of the label, or null when the link has no label.</param>
        public EdgeRoute(IReadOnlyList<SKPoint> points, SKPoint? labelCenter)
        {
            Points = points;
            LabelCenter = labelCenter;
        }
    }
}
