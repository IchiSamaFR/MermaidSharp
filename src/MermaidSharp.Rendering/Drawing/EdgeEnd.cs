using SkiaSharp;
using System;
using System.Collections.Generic;

namespace MermaidSharp.Rendering.Drawing
{
    /// <summary>
    /// Represents one end of a link: the point where it touches a node and the direction pointing along the link,
    /// away from the node.
    /// </summary>
    internal struct EdgeEnd
    {
        private const float DirectionSampleDistance = 12f;

        /// <summary>
        /// Gets the point where the link touches the node.
        /// </summary>
        public SKPoint Origin { get; }

        /// <summary>
        /// Gets the unit vector pointing along the link, away from the node.
        /// </summary>
        public SKPoint Direction { get; }

        /// <summary>
        /// Gets the unit vector perpendicular to <see cref="Direction"/>.
        /// </summary>
        public SKPoint Normal => new SKPoint(-Direction.Y, Direction.X);

        /// <summary>
        /// Initializes a new instance of the <see cref="EdgeEnd"/> structure.
        /// </summary>
        /// <param name="origin">Point where the link touches the node.</param>
        /// <param name="direction">Unit vector pointing along the link, away from the node.</param>
        public EdgeEnd(SKPoint origin, SKPoint direction)
        {
            Origin = origin;
            Direction = direction;
        }

        /// <summary>
        /// Computes the point located at the specified distances along and across the link.
        /// </summary>
        /// <param name="along">Distance along the link, away from the node.</param>
        /// <param name="across">Distance perpendicular to the link.</param>
        /// <returns>The computed point.</returns>
        public SKPoint At(float along, float across = 0f)
        {
            return new SKPoint(
                Origin.X + Direction.X * along + Normal.X * across,
                Origin.Y + Direction.Y * along + Normal.Y * across);
        }

        /// <summary>
        /// Creates the end of a link located at the start or at the end of a path.
        /// </summary>
        /// <param name="points">Points of the path, with at least two points.</param>
        /// <param name="atStart">True for the start of the path; false for its end.</param>
        /// <returns>The end of the link.</returns>
        /// <exception cref="ArgumentException">Thrown when the path has fewer than two points.</exception>
        public static EdgeEnd FromPath(IReadOnlyList<SKPoint> points, bool atStart)
        {
            if (points == null || points.Count < 2)
            {
                throw new ArgumentException("A path needs at least two points.", nameof(points));
            }

            var origin = atStart ? points[0] : points[points.Count - 1];
            var reference = origin;

            // Walks along the path until a point is far enough to give a stable direction.
            for (var i = 1; i < points.Count; i++)
            {
                reference = atStart ? points[i] : points[points.Count - 1 - i];
                if (SKPoint.Distance(origin, reference) >= DirectionSampleDistance)
                {
                    break;
                }
            }

            var vector = reference - origin;
            var length = vector.Length;
            var direction = length > 0f ? new SKPoint(vector.X / length, vector.Y / length) : new SKPoint(0f, 1f);
            return new EdgeEnd(origin, direction);
        }
    }
}
