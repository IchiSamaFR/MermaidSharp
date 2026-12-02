using MermaidSharp.Diagrams;
using MermaidSharp.Enums;
using MermaidSharp.Models;
using MermaidSharp.Rendering.Drawing;
using MermaidSharp.Rendering.Layout;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MermaidSharp.Rendering.Renderers
{
    /// <summary>
    /// Draws a class diagram: classes as boxes with their properties and methods, namespaces as groups, and
    /// relationships with UML markers.
    /// </summary>
    internal sealed class ClassDiagramRenderer : ADiagramRenderer
    {
        private const float PaddingX = 10f;
        private const float HeaderPaddingY = 8f;
        private const float SectionPaddingY = 5f;
        private const float MinClassWidth = 100f;
        private const float GroupTitlePaddingY = 4f;

        private readonly ClassDiagram _diagram;
        private readonly Dictionary<string, ClassNode> _classes =
            new Dictionary<string, ClassNode>(StringComparer.Ordinal);
        private readonly Dictionary<string, string> _classGroups =
            new Dictionary<string, string>(StringComparer.Ordinal);
        private readonly Dictionary<string, string> _groupTitles =
            new Dictionary<string, string>(StringComparer.Ordinal);

        /// <summary>
        /// Initializes a new instance of the <see cref="ClassDiagramRenderer"/> class.
        /// </summary>
        /// <param name="diagram">Diagram to draw.</param>
        /// <exception cref="ArgumentNullException">Thrown when the diagram is null.</exception>
        public ClassDiagramRenderer(ClassDiagram diagram)
            : base(diagram?.Title)
        {
            _diagram = diagram ?? throw new ArgumentNullException(nameof(diagram));
        }

        /// <inheritdoc />
        protected override GraphLayout ComputeLayout(RenderContext context)
        {
            _classes.Clear();
            _classGroups.Clear();
            _groupTitles.Clear();

            var builder = new GraphLayoutBuilder();
            var namespaces = _diagram.Namespaces.Where(n => n != null).ToList();
            for (var i = 0; i < namespaces.Count; i++)
            {
                var classes = namespaces[i].Classes.Where(c => c != null).ToList();
                var newClasses = classes.Where(c => !_classes.ContainsKey(c.Name)).ToList();
                if (newClasses.Count == 0)
                {
                    foreach (var node in classes)
                    {
                        MergeClass(node, null);
                    }

                    continue;
                }

                var groupId = "namespace-" + i;
                var titleWidth = context.MeasureText(namespaces[i].Name, context.BoldFont) + PaddingX * 2;
                builder.AddGroup(groupId, GetGroupTitleHeight(context), titleWidth);
                _groupTitles.Add(groupId, namespaces[i].Name);
                foreach (var node in classes)
                {
                    MergeClass(node, groupId);
                }
            }

            foreach (var node in _diagram.Nodes.Where(n => n != null))
            {
                MergeClass(node, null);
            }

            // Mermaid creates the classes that are only referenced by a relationship.
            foreach (var link in _diagram.Links.Where(l => l != null))
            {
                MergeClass(new ClassNode(link.SourceNode), null);
                MergeClass(new ClassNode(link.DestinationNode), null);
            }

            foreach (var pair in _classes)
            {
                AddClass(builder, context, pair.Value, _classGroups[pair.Key]);
            }

            foreach (var link in _diagram.Links.Where(l => l != null))
            {
                builder.AddEdge(link.SourceNode, link.DestinationNode, EdgePainter.MeasureLabel(context, link.Label));
            }

            return builder.Build();
        }

        /// <inheritdoc />
        protected override void Draw(SKCanvas canvas, RenderContext context, GraphLayout layout)
        {
            foreach (var pair in _groupTitles)
            {
                var bounds = layout.Groups[pair.Key];
                canvas.DrawRect(bounds, context.GroupFill);
                canvas.DrawRect(bounds, context.GroupBorder);
                context.DrawText(
                    canvas,
                    pair.Value,
                    bounds.MidX,
                    bounds.Top + GetGroupTitleHeight(context) / 2,
                    SKTextAlign.Center,
                    context.BoldFont);
            }

            var links = _diagram.Links.Where(l => l != null).ToList();
            for (var i = 0; i < links.Count; i++)
            {
                EdgePainter.DrawPath(canvas, layout.Edges[i].Points, GetLinePaint(context, links[i].LinkType));
            }

            foreach (var pair in _classes)
            {
                DrawClass(canvas, context, pair.Value, layout.Nodes[pair.Key]);
            }

            for (var i = 0; i < links.Count; i++)
            {
                var route = layout.Edges[i];
                if (route.Points.Count >= 2)
                {
                    DrawMarker(canvas, context, route.Points, links[i].LinkType);
                }

                if (route.LabelCenter.HasValue)
                {
                    EdgePainter.DrawLabel(canvas, context, links[i].Label, route.LabelCenter.Value);
                }
            }
        }

        /// <summary>
        /// Formats the title of a class, including its generic type.
        /// </summary>
        /// <param name="node">Class to format.</param>
        /// <returns>The title of the class, such as <c>List&lt;T&gt;</c>.</returns>
        internal static string FormatTitle(ClassNode node)
        {
            return string.IsNullOrEmpty(node.Type) ? node.Name : $"{node.Name}<{node.Type}>";
        }

        /// <summary>
        /// Formats a property as displayed in a class box.
        /// </summary>
        /// <param name="property">Property to format.</param>
        /// <returns>The formatted property, such as <c>+int Id</c>.</returns>
        internal static string FormatProperty(ClassProperty property)
        {
            var type = string.IsNullOrEmpty(property.Type) ? string.Empty : property.Type + " ";
            return FormatVisibility(property.Visibility) + type + property.Name;
        }

        /// <summary>
        /// Formats a method as displayed in a class box.
        /// </summary>
        /// <param name="method">Method to format.</param>
        /// <returns>The formatted method, such as <c>+Find(int id) User</c>.</returns>
        internal static string FormatMethod(ClassMethod method)
        {
            var parameters = string.Join(
                ", ",
                method.Parameters
                    .Where(p => p != null)
                    .Select(p => string.IsNullOrEmpty(p.Type) ? p.Name : $"{p.Type} {p.Name}"));
            var returnType = string.IsNullOrEmpty(method.ReturnType) ? string.Empty : " " + method.ReturnType;
            return $"{FormatVisibility(method.Visibility)}{method.Name}({parameters}){returnType}";
        }

        private static string FormatVisibility(ClassPropertyVisibility visibility)
        {
            switch (visibility)
            {
                case ClassPropertyVisibility.Public:
                    return "+";
                case ClassPropertyVisibility.Private:
                    return "-";
                case ClassPropertyVisibility.Protected:
                    return "#";
                case ClassPropertyVisibility.Internal:
                    return "~";
                default:
                    return string.Empty;
            }
        }

        private static float GetGroupTitleHeight(RenderContext context)
        {
            return context.LineHeight + GroupTitlePaddingY * 2;
        }

        private static float GetHeaderHeight(RenderContext context)
        {
            return context.LineHeight + HeaderPaddingY * 2;
        }

        private static float GetSectionHeight(RenderContext context, int lineCount)
        {
            return lineCount * context.LineHeight + SectionPaddingY * 2;
        }

        private static List<string> GetPropertyLines(ClassNode node)
        {
            return node.Properties.Where(p => p != null).Select(FormatProperty).ToList();
        }

        private static List<string> GetMethodLines(ClassNode node)
        {
            return node.Methods.Where(m => m != null).Select(FormatMethod).ToList();
        }

        private void AddClass(GraphLayoutBuilder builder, RenderContext context, ClassNode node, string groupId)
        {
            var properties = GetPropertyLines(node);
            var methods = GetMethodLines(node);
            var width = Math.Max(MinClassWidth, context.MeasureText(FormatTitle(node), context.BoldFont));
            foreach (var line in properties.Concat(methods))
            {
                width = Math.Max(width, context.MeasureText(line, context.Font));
            }

            var height = GetHeaderHeight(context);
            if (properties.Count > 0 || methods.Count > 0)
            {
                height += GetSectionHeight(context, properties.Count) + GetSectionHeight(context, methods.Count);
            }

            builder.AddNode(node.Name, new SKSize(width + PaddingX * 2, height), groupId);
        }

        private void MergeClass(ClassNode node, string groupId)
        {
            ClassNode existing;
            if (!_classes.TryGetValue(node.Name, out existing))
            {
                _classes.Add(node.Name, node);
                _classGroups.Add(node.Name, groupId);
                return;
            }

            existing.Properties.AddRange(node.Properties.Where(property =>
                property != null && !existing.Properties.Any(existingProperty =>
                    existingProperty != null && existingProperty.ToString() == property.ToString())));
            existing.Methods.AddRange(node.Methods.Where(method =>
                method != null && !existing.Methods.Any(existingMethod =>
                    existingMethod != null && existingMethod.ToString() == method.ToString())));

            if (string.IsNullOrEmpty(existing.Type))
            {
                existing.Type = node.Type;
            }
        }

        private static void DrawClass(SKCanvas canvas, RenderContext context, ClassNode node, SKRect bounds)
        {
            canvas.DrawRect(bounds, context.NodeFill);

            var headerHeight = GetHeaderHeight(context);
            context.DrawText(
                canvas,
                FormatTitle(node),
                bounds.MidX,
                bounds.Top + headerHeight / 2,
                SKTextAlign.Center,
                context.BoldFont);

            var properties = GetPropertyLines(node);
            var methods = GetMethodLines(node);
            if (properties.Count > 0 || methods.Count > 0)
            {
                var top = bounds.Top + headerHeight;
                top = DrawSection(canvas, context, bounds, top, properties);
                DrawSection(canvas, context, bounds, top, methods);
            }

            canvas.DrawRect(bounds, context.NodeBorder);
        }

        private static float DrawSection(
            SKCanvas canvas, RenderContext context, SKRect bounds, float top, IReadOnlyList<string> lines)
        {
            canvas.DrawLine(bounds.Left, top, bounds.Right, top, context.NodeBorder);
            for (var i = 0; i < lines.Count; i++)
            {
                var centerY = top + SectionPaddingY + context.LineHeight * (i + 0.5f);
                context.DrawText(canvas, lines[i], bounds.Left + PaddingX, centerY, SKTextAlign.Left, context.Font);
            }

            return top + GetSectionHeight(context, lines.Count);
        }

        private static SKPaint GetLinePaint(RenderContext context, ClassLinkType linkType)
        {
            switch (linkType)
            {
                case ClassLinkType.Dependency:
                case ClassLinkType.Realization:
                case ClassLinkType.DashedLink:
                    return context.DashedLinePaint;
                default:
                    return context.LinePaint;
            }
        }

        private static void DrawMarker(
            SKCanvas canvas, RenderContext context, IReadOnlyList<SKPoint> points, ClassLinkType linkType)
        {
            // Inheritance, composition and aggregation mark the source class; the other types mark the target.
            switch (linkType)
            {
                case ClassLinkType.Inheritance:
                    MarkerPainter.DrawTriangle(canvas, context, EdgeEnd.FromPath(points, true));
                    break;
                case ClassLinkType.Composition:
                    MarkerPainter.DrawDiamond(canvas, context, EdgeEnd.FromPath(points, true), true);
                    break;
                case ClassLinkType.Aggregation:
                    MarkerPainter.DrawDiamond(canvas, context, EdgeEnd.FromPath(points, true), false);
                    break;
                case ClassLinkType.Association:
                case ClassLinkType.Dependency:
                    MarkerPainter.DrawArrow(canvas, context, EdgeEnd.FromPath(points, false));
                    break;
                case ClassLinkType.Realization:
                    MarkerPainter.DrawTriangle(canvas, context, EdgeEnd.FromPath(points, false));
                    break;
            }
        }
    }
}
