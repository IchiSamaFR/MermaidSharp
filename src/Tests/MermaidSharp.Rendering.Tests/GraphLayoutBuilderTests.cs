using MermaidSharp.Rendering.Layout;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using SkiaSharp;
using System;
using System.Linq;

namespace MermaidSharp.Rendering.Tests
{
    [TestClass]
    public class GraphLayoutBuilderTests
    {
        private const float BorderTolerance = 2f;

        private static bool IsOnBorder(SKPoint point, SKRect rect)
        {
            var inflated = SKRect.Inflate(rect, BorderTolerance, BorderTolerance);
            var deflated = SKRect.Inflate(rect, -BorderTolerance, -BorderTolerance);
            return inflated.Contains(point) && !deflated.Contains(point);
        }

        [TestMethod]
        public void Build_ReturnsEmptyLayout_WhenGraphHasNoNode()
        {
            // Arrange
            var builder = new GraphLayoutBuilder();

            // Act
            var layout = builder.Build();

            // Assert
            Assert.AreEqual(SKSize.Empty, layout.Size);
            Assert.IsEmpty(layout.Nodes);
            Assert.IsEmpty(layout.Edges);
        }

        [TestMethod]
        public void Build_PlacesSourceAboveTarget_WhenNodesAreLinked()
        {
            // Arrange
            var builder = new GraphLayoutBuilder();
            builder.AddNode("A", new SKSize(100, 40));
            builder.AddNode("B", new SKSize(100, 40));
            builder.AddEdge("A", "B", SKSize.Empty);

            // Act
            var layout = builder.Build();

            // Assert
            Assert.IsLessThanOrEqualTo(layout.Nodes["B"].Top, layout.Nodes["A"].Bottom);
        }

        [TestMethod]
        public void Build_KeepsNodeSizesAndAvoidsOverlaps_WhenGraphHasSeveralNodes()
        {
            // Arrange
            var builder = new GraphLayoutBuilder();
            var ids = new[] { "A", "B", "C", "D" };
            foreach (var id in ids)
            {
                builder.AddNode(id, new SKSize(120, 50));
            }

            builder.AddEdge("A", "B", SKSize.Empty);
            builder.AddEdge("A", "C", SKSize.Empty);
            builder.AddEdge("A", "D", SKSize.Empty);

            // Act
            var layout = builder.Build();

            // Assert
            foreach (var id in ids)
            {
                Assert.AreEqual(120f, layout.Nodes[id].Width, 0.01f);
                Assert.AreEqual(50f, layout.Nodes[id].Height, 0.01f);
                Assert.IsTrue(layout.Nodes[id].Left >= -0.01f && layout.Nodes[id].Top >= -0.01f);
                Assert.IsLessThanOrEqualTo(layout.Size.Width + 0.01f, layout.Nodes[id].Right);
                Assert.IsLessThanOrEqualTo(layout.Size.Height + 0.01f, layout.Nodes[id].Bottom);
            }

            foreach (var first in ids)
            {
                foreach (var second in ids.Where(i => string.CompareOrdinal(i, first) > 0))
                {
                    Assert.IsFalse(
                        layout.Nodes[first].IntersectsWith(layout.Nodes[second]),
                        $"{first} overlaps {second}.");
                }
            }
        }

        [TestMethod]
        public void Build_RoutesEdgeFromSourceBorderToTargetBorder_WhenNodesAreLinked()
        {
            // Arrange
            var builder = new GraphLayoutBuilder();
            builder.AddNode("A", new SKSize(100, 40));
            builder.AddNode("B", new SKSize(100, 40));
            builder.AddEdge("A", "B", new SKSize(40, 20));

            // Act
            var layout = builder.Build();

            // Assert
            var route = layout.Edges.Single();
            Assert.IsGreaterThanOrEqualTo(2, route.Points.Count);
            Assert.IsTrue(IsOnBorder(route.Points.First(), layout.Nodes["A"]), "The path does not start on A.");
            Assert.IsTrue(IsOnBorder(route.Points.Last(), layout.Nodes["B"]), "The path does not end on B.");
            Assert.IsTrue(route.LabelCenter.HasValue);
        }

        [TestMethod]
        public void Build_ReturnsNoLabelCenter_WhenEdgeHasNoLabel()
        {
            // Arrange
            var builder = new GraphLayoutBuilder();
            builder.AddNode("A", new SKSize(100, 40));
            builder.AddNode("B", new SKSize(100, 40));
            builder.AddEdge("A", "B", SKSize.Empty);

            // Act
            var layout = builder.Build();

            // Assert
            Assert.IsFalse(layout.Edges.Single().LabelCenter.HasValue);
        }

        [TestMethod]
        public void Build_KeepsLabelCenterInsideBounds_WhenLabelIsWiderThanNodes()
        {
            // Arrange
            var builder = new GraphLayoutBuilder();
            builder.AddNode("A", new SKSize(100, 40));
            builder.AddNode("B", new SKSize(100, 40));
            builder.AddEdge("A", "B", new SKSize(500, 20));

            // Act
            var layout = builder.Build();
            var labelCenter = layout.Edges.Single().LabelCenter.Value;

            // Assert
            Assert.IsTrue(labelCenter.X >= 0f && labelCenter.X <= layout.Size.Width);
            Assert.IsTrue(labelCenter.Y >= 0f && labelCenter.Y <= layout.Size.Height);
        }

        [TestMethod]
        public void Build_SurroundsGroupNodes_WhenNodesBelongToGroup()
        {
            // Arrange
            var builder = new GraphLayoutBuilder();
            builder.AddGroup("G", 20f);
            builder.AddNode("A", new SKSize(100, 40), "G");
            builder.AddNode("B", new SKSize(100, 40), "G");
            builder.AddNode("C", new SKSize(100, 40));
            builder.AddEdge("A", "B", SKSize.Empty);
            builder.AddEdge("C", "A", SKSize.Empty);

            // Act
            var layout = builder.Build();

            // Assert
            var group = layout.Groups["G"];
            Assert.IsTrue(group.Contains(layout.Nodes["A"]));
            Assert.IsTrue(group.Contains(layout.Nodes["B"]));
            Assert.IsFalse(group.IntersectsWith(layout.Nodes["C"]));
        }

        [TestMethod]
        public void AddNode_ThrowsArgumentException_WhenNodeAlreadyExists()
        {
            // Arrange
            var builder = new GraphLayoutBuilder();
            builder.AddNode("A", new SKSize(10, 10));

            // Act & Assert
            Assert.ThrowsExactly<ArgumentException>(() => builder.AddNode("A", new SKSize(10, 10)));
        }

        [TestMethod]
        public void AddNode_ThrowsArgumentException_WhenGroupDoesNotExist()
        {
            // Arrange
            var builder = new GraphLayoutBuilder();

            // Act & Assert
            Assert.ThrowsExactly<ArgumentException>(() => builder.AddNode("A", new SKSize(10, 10), "Missing"));
        }

        [TestMethod]
        public void AddEdge_ThrowsArgumentException_WhenNodeDoesNotExist()
        {
            // Arrange
            var builder = new GraphLayoutBuilder();
            builder.AddNode("A", new SKSize(10, 10));

            // Act & Assert
            Assert.ThrowsExactly<ArgumentException>(() => builder.AddEdge("A", "Missing", SKSize.Empty));
        }
    }
}
