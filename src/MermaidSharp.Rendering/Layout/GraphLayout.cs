using SkiaSharp;
using System.Collections.Generic;

namespace MermaidSharp.Rendering.Layout
{
    /// <summary>
    /// Represents the computed positions of the nodes, groups and links of a graph, with the origin at the top-left
    /// corner of the graph.
    /// </summary>
    internal sealed class GraphLayout
    {
        /// <summary>
        /// Gets the size of the area covered by the graph.
        /// </summary>
        public SKSize Size { get; }

        /// <summary>
        /// Gets the bounds of each node, indexed by node identifier.
        /// </summary>
        public IReadOnlyDictionary<string, SKRect> Nodes { get; }

        /// <summary>
        /// Gets the bounds of each group, indexed by group identifier.
        /// </summary>
        public IReadOnlyDictionary<string, SKRect> Groups { get; }

        /// <summary>
        /// Gets the route of each link, in the order the links were added.
        /// </summary>
        public IReadOnlyList<EdgeRoute> Edges { get; }

        /// <summary>
        /// Initializes a new instance of the <see cref="GraphLayout"/> class.
        /// </summary>
        /// <param name="size">Size of the area covered by the graph.</param>
        /// <param name="nodes">Bounds of each node, indexed by node identifier.</param>
        /// <param name="groups">Bounds of each group, indexed by group identifier.</param>
        /// <param name="edges">Route of each link, in the order the links were added.</param>
        public GraphLayout(
            SKSize size,
            IReadOnlyDictionary<string, SKRect> nodes,
            IReadOnlyDictionary<string, SKRect> groups,
            IReadOnlyList<EdgeRoute> edges)
        {
            Size = size;
            Nodes = nodes;
            Groups = groups;
            Edges = edges;
        }
    }
}
