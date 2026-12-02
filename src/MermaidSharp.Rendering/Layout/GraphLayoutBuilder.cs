using Microsoft.Msagl.Core.Geometry;
using Microsoft.Msagl.Core.Geometry.Curves;
using Microsoft.Msagl.Core.Layout;
using Microsoft.Msagl.Core.Routing;
using Microsoft.Msagl.Layout.Layered;
using Microsoft.Msagl.Miscellaneous;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MermaidSharp.Rendering.Layout
{
    /// <summary>
    /// Collects the nodes, groups and links of a graph and computes a layered layout with the Microsoft Automatic
    /// Graph Layout library.
    /// </summary>
    internal sealed class GraphLayoutBuilder
    {
        private const double NodeSeparation = 40;
        private const double LayerSeparation = 60;
        private const double GroupMargin = 15;
        private const double GroupPadding = 10;
        private const int CurveSampleCount = 16;

        private readonly GeometryGraph _graph = new GeometryGraph();
        private readonly Dictionary<string, Node> _nodes = new Dictionary<string, Node>(StringComparer.Ordinal);
        private readonly Dictionary<string, Cluster> _groups =
            new Dictionary<string, Cluster>(StringComparer.Ordinal);
        private readonly Dictionary<Node, string> _nodeGroups = new Dictionary<Node, string>();
        private readonly List<Edge> _edges = new List<Edge>();

        /// <summary>
        /// Gets a value indicating whether a node with the specified identifier has been added.
        /// </summary>
        /// <param name="id">Identifier of the node.</param>
        /// <returns>True when the node exists; otherwise, false.</returns>
        public bool ContainsNode(string id)
        {
            return _nodes.ContainsKey(id);
        }

        /// <summary>
        /// Adds a group that surrounds the nodes assigned to it.
        /// </summary>
        /// <param name="id">Unique identifier of the group.</param>
        /// <param name="headerHeight">Height reserved at the top of the group for its title.</param>
        /// <exception cref="ArgumentException">Thrown when a group with the same identifier already exists.</exception>
        public void AddGroup(string id, float headerHeight)
        {
            if (_groups.ContainsKey(id))
            {
                throw new ArgumentException($"The group '{id}' already exists.", nameof(id));
            }

            var cluster = new Cluster
            {
                UserData = id,
                RectangularBoundary = new RectangularClusterBoundary
                {
                    LeftMargin = GroupPadding,
                    RightMargin = GroupPadding,
                    BottomMargin = GroupPadding,
                    TopMargin = GroupPadding + headerHeight
                },
                BoundaryCurve = CurveFactory.CreateRectangle(1, 1, new Point())
            };
            _groups.Add(id, cluster);
        }

        /// <summary>
        /// Adds a rectangular node to the graph.
        /// </summary>
        /// <param name="id">Unique identifier of the node.</param>
        /// <param name="size">Size of the node.</param>
        /// <param name="groupId">Identifier of the group that contains the node, or null for a top-level node.</param>
        /// <exception cref="ArgumentException">
        /// Thrown when the node already exists or when the group does not exist.
        /// </exception>
        public void AddNode(string id, SKSize size, string groupId = null)
        {
            if (_nodes.ContainsKey(id))
            {
                throw new ArgumentException($"The node '{id}' already exists.", nameof(id));
            }

            if (groupId != null && !_groups.ContainsKey(groupId))
            {
                throw new ArgumentException($"The group '{groupId}' does not exist.", nameof(groupId));
            }

            var node = new Node(CurveFactory.CreateRectangle(size.Width, size.Height, new Point()), id);
            _graph.Nodes.Add(node);
            _nodes.Add(id, node);
            if (groupId != null)
            {
                _nodeGroups.Add(node, groupId);
            }
        }

        /// <summary>
        /// Adds a link between two existing nodes.
        /// </summary>
        /// <param name="sourceId">Identifier of the source node.</param>
        /// <param name="targetId">Identifier of the target node.</param>
        /// <param name="labelSize">Size of the label, or <see cref="SKSize.Empty"/> when the link has no label.</param>
        /// <exception cref="ArgumentException">Thrown when one of the nodes does not exist.</exception>
        public void AddEdge(string sourceId, string targetId, SKSize labelSize)
        {
            var source = GetNode(sourceId, nameof(sourceId));
            var target = GetNode(targetId, nameof(targetId));

            var edge = labelSize.IsEmpty
                ? new Edge(source, target)
                : new Edge(source, target, labelSize.Width, labelSize.Height, 1);
            _graph.Edges.Add(edge);
            _edges.Add(edge);
        }

        /// <summary>
        /// Computes the positions of the nodes, groups and links.
        /// </summary>
        /// <returns>The computed layout, with the origin at the top-left corner of the graph.</returns>
        public GraphLayout Build()
        {
            if (_nodes.Count == 0)
            {
                return new GraphLayout(
                    SKSize.Empty,
                    new Dictionary<string, SKRect>(),
                    new Dictionary<string, SKRect>(),
                    new List<EdgeRoute>());
            }

            AssignGroups();

            var settings = new SugiyamaLayoutSettings
            {
                NodeSeparation = NodeSeparation,
                LayerSeparation = LayerSeparation,
                ClusterMargin = GroupMargin
            };
            settings.EdgeRoutingSettings.EdgeRoutingMode = EdgeRoutingMode.SugiyamaSplines;
            LayoutHelpers.CalculateLayout(_graph, settings, null, null);

            var bounds = ComputeBounds();
            Func<Point, SKPoint> transform = p => new SKPoint(
                (float)(p.X - bounds.Left),
                (float)(bounds.Top - p.Y));

            var nodes = _nodes.ToDictionary(
                pair => pair.Key,
                pair => ToRect(pair.Value.BoundingBox, transform),
                StringComparer.Ordinal);
            var groups = _groups.ToDictionary(
                pair => pair.Key,
                pair => ToRect(pair.Value.BoundingBox, transform),
                StringComparer.Ordinal);
            var edges = _edges.Select(e => ToRoute(e, transform)).ToList();

            return new GraphLayout(
                new SKSize((float)bounds.Width, (float)bounds.Height),
                nodes,
                groups,
                edges);
        }

        private Node GetNode(string id, string paramName)
        {
            Node node;
            if (id == null || !_nodes.TryGetValue(id, out node))
            {
                throw new ArgumentException($"The node '{id}' does not exist.", paramName);
            }

            return node;
        }

        private void AssignGroups()
        {
            if (_groups.Count == 0)
            {
                return;
            }

            var root = _graph.RootCluster;
            foreach (var cluster in _groups.Values)
            {
                root.AddChild(cluster);
            }

            foreach (var node in _nodes.Values)
            {
                string groupId;
                if (_nodeGroups.TryGetValue(node, out groupId))
                {
                    _groups[groupId].AddChild(node);
                }
                else
                {
                    root.AddChild(node);
                }
            }
        }

        private Rectangle ComputeBounds()
        {
            var bounds = Rectangle.CreateAnEmptyBox();
            foreach (var node in _nodes.Values)
            {
                bounds.Add(node.BoundingBox);
            }

            foreach (var cluster in _groups.Values)
            {
                bounds.Add(cluster.BoundingBox);
            }

            foreach (var edge in _edges)
            {
                if (edge.Curve != null)
                {
                    bounds.Add(edge.Curve.BoundingBox);
                }

                if (edge.Label != null)
                {
                    bounds.Add(edge.Label.BoundingBox);
                }
            }

            return bounds;
        }

        private static SKRect ToRect(Rectangle box, Func<Point, SKPoint> transform)
        {
            var topLeft = transform(box.LeftTop);
            return SKRect.Create(topLeft.X, topLeft.Y, (float)box.Width, (float)box.Height);
        }

        private static EdgeRoute ToRoute(Edge edge, Func<Point, SKPoint> transform)
        {
            var points = edge.Curve != null
                ? SampleCurve(edge.Curve).Select(transform).ToList()
                : StraightRoute(edge).Select(transform).ToList();

            // Orients the path from the source node to the target node.
            if (points.Count > 1 && edge.Source != edge.Target)
            {
                var sourceCenter = transform(edge.Source.Center);
                var startDistance = SKPoint.Distance(points[0], sourceCenter);
                var endDistance = SKPoint.Distance(points[points.Count - 1], sourceCenter);
                if (endDistance < startDistance)
                {
                    points.Reverse();
                }
            }

            // Places the label on the middle of the path, as Mermaid does, rather than beside it.
            SKPoint? labelCenter = null;
            if (edge.Label != null)
            {
                labelCenter = points.Count > 1 ? GetMidpoint(points) : transform(edge.Label.Center);
            }

            return new EdgeRoute(points, labelCenter);
        }

        private static SKPoint GetMidpoint(IReadOnlyList<SKPoint> points)
        {
            var total = 0f;
            for (var i = 1; i < points.Count; i++)
            {
                total += SKPoint.Distance(points[i - 1], points[i]);
            }

            var remaining = total / 2;
            for (var i = 1; i < points.Count; i++)
            {
                var length = SKPoint.Distance(points[i - 1], points[i]);
                if (length >= remaining && length > 0f)
                {
                    var ratio = remaining / length;
                    return new SKPoint(
                        points[i - 1].X + (points[i].X - points[i - 1].X) * ratio,
                        points[i - 1].Y + (points[i].Y - points[i - 1].Y) * ratio);
                }

                remaining -= length;
            }

            return points[points.Count - 1];
        }

        private static IEnumerable<Point> SampleCurve(ICurve curve)
        {
            var composite = curve as Curve;
            var segments = composite != null ? composite.Segments : (IEnumerable<ICurve>)new[] { curve };
            var first = true;
            foreach (var segment in segments)
            {
                if (first)
                {
                    yield return segment.Start;
                    first = false;
                }

                if (segment is LineSegment)
                {
                    yield return segment.End;
                    continue;
                }

                var step = (segment.ParEnd - segment.ParStart) / CurveSampleCount;
                for (var i = 1; i <= CurveSampleCount; i++)
                {
                    yield return segment[segment.ParStart + step * i];
                }
            }
        }

        private static IEnumerable<Point> StraightRoute(Edge edge)
        {
            var line = new LineSegment(edge.Source.Center, edge.Target.Center);
            yield return ClipToBoundary(line, edge.Source.BoundaryCurve, edge.Source.Center);
            yield return ClipToBoundary(line, edge.Target.BoundaryCurve, edge.Target.Center);
        }

        private static Point ClipToBoundary(LineSegment line, ICurve boundary, Point fallback)
        {
            var intersection = Curve.GetAllIntersections(line, boundary, true).FirstOrDefault();
            return intersection != null ? intersection.IntersectionPoint : fallback;
        }
    }
}
