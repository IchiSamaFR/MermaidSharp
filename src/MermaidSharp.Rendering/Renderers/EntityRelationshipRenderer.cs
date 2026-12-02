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
    /// Draws an entity-relationship diagram: entities as tables of attributes and relationships with crow's foot
    /// markers.
    /// </summary>
    internal sealed class EntityRelationshipRenderer : ADiagramRenderer
    {
        private const float CellPaddingX = 10f;
        private const float RowPaddingY = 4f;
        private const float HeaderPaddingY = 8f;
        private const float MinEntityWidth = 100f;
        private const float EmptyEntityHeight = 60f;
        private const int AttributeCellCount = 4;

        private readonly EntityRelationshipDiagram _diagram;
        private readonly Dictionary<string, EntityRelationNode> _entities =
            new Dictionary<string, EntityRelationNode>(StringComparer.Ordinal);
        private readonly Dictionary<string, float[]> _cellWidths = new Dictionary<string, float[]>(StringComparer.Ordinal);

        /// <summary>
        /// Initializes a new instance of the <see cref="EntityRelationshipRenderer"/> class.
        /// </summary>
        /// <param name="diagram">Diagram to draw.</param>
        /// <exception cref="ArgumentNullException">Thrown when the diagram is null.</exception>
        public EntityRelationshipRenderer(EntityRelationshipDiagram diagram)
            : base(diagram?.Title)
        {
            _diagram = diagram ?? throw new ArgumentNullException(nameof(diagram));
        }

        /// <inheritdoc />
        protected override GraphLayout ComputeLayout(RenderContext context)
        {
            _entities.Clear();
            _cellWidths.Clear();

            var builder = new GraphLayoutBuilder();
            foreach (var node in _diagram.Nodes.Where(n => n != null))
            {
                AddEntity(builder, context, node);
            }

            // Mermaid creates the entities that are only referenced by a relationship.
            foreach (var link in _diagram.Links.Where(l => l != null))
            {
                AddEntity(builder, context, new EntityRelationNode(link.SourceNode));
                AddEntity(builder, context, new EntityRelationNode(link.DestinationNode));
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
            var links = _diagram.Links.Where(l => l != null).ToList();
            for (var i = 0; i < links.Count; i++)
            {
                EdgePainter.DrawPath(canvas, layout.Edges[i].Points, context.LinePaint);
            }

            foreach (var pair in _entities)
            {
                DrawEntity(canvas, context, pair.Value, layout.Nodes[pair.Key]);
            }

            for (var i = 0; i < links.Count; i++)
            {
                var route = layout.Edges[i];
                if (route.Points.Count >= 2)
                {
                    DrawCardinality(canvas, context, EdgeEnd.FromPath(route.Points, true), links[i].SourceRelation);
                    DrawCardinality(
                        canvas, context, EdgeEnd.FromPath(route.Points, false), links[i].DestinationRelation);
                }

                if (route.LabelCenter.HasValue)
                {
                    EdgePainter.DrawLabel(canvas, context, links[i].Label, route.LabelCenter.Value);
                }
            }
        }

        /// <summary>
        /// Formats the key constraints of a column, such as <c>PK, FK</c>.
        /// </summary>
        /// <param name="keyType">Key constraints of the column.</param>
        /// <returns>The formatted constraints, or an empty string when the column has none.</returns>
        internal static string FormatKeys(RelationConstraintType keyType)
        {
            var keys = new List<string>();
            if ((keyType & RelationConstraintType.PrimaryKey) != 0)
            {
                keys.Add("PK");
            }

            if ((keyType & RelationConstraintType.ForeignKey) != 0)
            {
                keys.Add("FK");
            }

            if ((keyType & RelationConstraintType.UniqueKey) != 0)
            {
                keys.Add("UK");
            }

            return string.Join(", ", keys);
        }

        private static string GetDisplayName(EntityRelationNode node)
        {
            return string.IsNullOrEmpty(node.Text) ? node.Name : node.Text;
        }

        private static string[] GetCells(EntityRelationColumn column)
        {
            return new[] { column.Type, column.Name, FormatKeys(column.ColumnKeyType), column.Comment };
        }

        private void AddEntity(GraphLayoutBuilder builder, RenderContext context, EntityRelationNode node)
        {
            if (_entities.ContainsKey(node.Name))
            {
                return;
            }

            var columns = node.Columns ?? new List<EntityRelationColumn>();
            var widths = new float[AttributeCellCount];
            foreach (var column in columns.Where(c => c != null))
            {
                var cells = GetCells(column);
                for (var i = 0; i < AttributeCellCount; i++)
                {
                    var textWidth = context.MeasureText(cells[i], context.Font);
                    if (textWidth > 0f)
                    {
                        widths[i] = Math.Max(widths[i], textWidth + CellPaddingX * 2);
                    }
                }
            }

            var headerWidth = context.MeasureText(GetDisplayName(node), context.BoldFont) + CellPaddingX * 2;
            var width = Math.Max(Math.Max(MinEntityWidth, headerWidth), widths.Sum());

            // Gives the extra width to the last non-empty cell so that the rows fill the entity.
            var lastCell = Array.FindLastIndex(widths, w => w > 0f);
            if (lastCell >= 0)
            {
                widths[lastCell] += width - widths.Sum();
            }

            var rowCount = columns.Count(c => c != null);
            var height = rowCount == 0
                ? Math.Max(EmptyEntityHeight, GetHeaderHeight(context))
                : GetHeaderHeight(context) + rowCount * GetRowHeight(context);

            _entities.Add(node.Name, node);
            _cellWidths.Add(node.Name, widths);
            builder.AddNode(node.Name, new SKSize(width, height));
        }

        private static float GetHeaderHeight(RenderContext context)
        {
            return context.LineHeight + HeaderPaddingY * 2;
        }

        private static float GetRowHeight(RenderContext context)
        {
            return context.LineHeight + RowPaddingY * 2;
        }

        private void DrawEntity(SKCanvas canvas, RenderContext context, EntityRelationNode node, SKRect bounds)
        {
            var columns = (node.Columns ?? new List<EntityRelationColumn>()).Where(c => c != null).ToList();
            var name = GetDisplayName(node);

            if (columns.Count == 0)
            {
                canvas.DrawRect(bounds, context.NodeFill);
                canvas.DrawRect(bounds, context.NodeBorder);
                context.DrawText(canvas, name, bounds.MidX, bounds.MidY, SKTextAlign.Center, context.BoldFont);
                return;
            }

            var headerHeight = GetHeaderHeight(context);
            var header = SKRect.Create(bounds.Left, bounds.Top, bounds.Width, headerHeight);
            canvas.DrawRect(header, context.NodeFill);
            context.DrawText(canvas, name, header.MidX, header.MidY, SKTextAlign.Center, context.BoldFont);

            var widths = _cellWidths[node.Name];
            var rowHeight = GetRowHeight(context);
            for (var row = 0; row < columns.Count; row++)
            {
                var top = bounds.Top + headerHeight + row * rowHeight;
                var rowRect = SKRect.Create(bounds.Left, top, bounds.Width, rowHeight);
                canvas.DrawRect(rowRect, row % 2 == 0 ? context.RowOddFill : context.RowEvenFill);

                var cells = GetCells(columns[row]);
                var left = bounds.Left;
                for (var i = 0; i < AttributeCellCount; i++)
                {
                    if (widths[i] <= 0f)
                    {
                        continue;
                    }

                    context.DrawText(
                        canvas, cells[i], left + CellPaddingX, rowRect.MidY, SKTextAlign.Left, context.Font);
                    left += widths[i];
                    if (left < bounds.Right)
                    {
                        canvas.DrawLine(left, top, left, top + rowHeight, context.NodeBorder);
                    }
                }

                canvas.DrawLine(bounds.Left, top, bounds.Right, top, context.NodeBorder);
            }

            canvas.DrawRect(bounds, context.NodeBorder);
        }

        private static void DrawCardinality(SKCanvas canvas, RenderContext context, EdgeEnd end, RelationLinkType type)
        {
            switch (type)
            {
                case RelationLinkType.ExactlyOne:
                    MarkerPainter.DrawBar(canvas, context, end, MarkerPainter.NearBarDistance);
                    MarkerPainter.DrawBar(canvas, context, end, MarkerPainter.FarBarDistance);
                    break;
                case RelationLinkType.ZeroOrOne:
                    MarkerPainter.DrawBar(canvas, context, end, MarkerPainter.NearBarDistance);
                    MarkerPainter.DrawCircle(canvas, context, end, MarkerPainter.BarCircleDistance);
                    break;
                case RelationLinkType.OneOrMore:
                    MarkerPainter.DrawCrowFoot(canvas, context, end);
                    MarkerPainter.DrawBar(canvas, context, end, MarkerPainter.CrowFootBarDistance);
                    break;
                case RelationLinkType.ZeroOrMore:
                    MarkerPainter.DrawCrowFoot(canvas, context, end);
                    MarkerPainter.DrawCircle(canvas, context, end, MarkerPainter.CrowFootCircleDistance);
                    break;
            }
        }
    }
}
