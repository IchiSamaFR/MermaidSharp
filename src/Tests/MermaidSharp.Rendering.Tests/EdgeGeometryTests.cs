using MermaidSharp.Rendering.Drawing;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using SkiaSharp;
using System;

namespace MermaidSharp.Rendering.Tests
{
    [TestClass]
    public class EdgeGeometryTests
    {
        private const float Tolerance = 0.001f;

        private static void AssertPoint(SKPoint expected, SKPoint actual)
        {
            Assert.AreEqual(expected.X, actual.X, Tolerance);
            Assert.AreEqual(expected.Y, actual.Y, Tolerance);
        }

        [TestMethod]
        public void FromPath_PointsAwayFromSource_WhenEndIsAtStart()
        {
            // Arrange
            var points = new[] { new SKPoint(10, 10), new SKPoint(10, 110) };

            // Act
            var end = EdgeEnd.FromPath(points, true);

            // Assert
            AssertPoint(new SKPoint(10, 10), end.Origin);
            AssertPoint(new SKPoint(0, 1), end.Direction);
        }

        [TestMethod]
        public void FromPath_PointsAwayFromTarget_WhenEndIsAtEnd()
        {
            // Arrange
            var points = new[] { new SKPoint(0, 0), new SKPoint(100, 0) };

            // Act
            var end = EdgeEnd.FromPath(points, false);

            // Assert
            AssertPoint(new SKPoint(100, 0), end.Origin);
            AssertPoint(new SKPoint(-1, 0), end.Direction);
        }

        [TestMethod]
        public void FromPath_IgnoresPointsTooCloseToTheEnd_WhenComputingDirection()
        {
            // Arrange: the second point is almost on the origin and would give a misleading direction.
            var points = new[] { new SKPoint(0, 0), new SKPoint(1, 0), new SKPoint(1, 50) };

            // Act
            var end = EdgeEnd.FromPath(points, true);

            // Assert
            var expected = new SKPoint(1, 50);
            var length = expected.Length;
            AssertPoint(new SKPoint(expected.X / length, expected.Y / length), end.Direction);
        }

        [TestMethod]
        public void FromPath_ReturnsUnitDirection_WhenPathIsDiagonal()
        {
            // Arrange
            var points = new[] { new SKPoint(0, 0), new SKPoint(30, 40) };

            // Act
            var end = EdgeEnd.FromPath(points, true);

            // Assert
            Assert.AreEqual(1f, end.Direction.Length, Tolerance);
            AssertPoint(new SKPoint(0.6f, 0.8f), end.Direction);
        }

        [TestMethod]
        public void FromPath_ReturnsDownwardDirection_WhenPathHasZeroLength()
        {
            // Arrange
            var points = new[] { new SKPoint(5, 5), new SKPoint(5, 5) };

            // Act
            var end = EdgeEnd.FromPath(points, true);

            // Assert
            AssertPoint(new SKPoint(0, 1), end.Direction);
        }

        [TestMethod]
        public void FromPath_ThrowsArgumentException_WhenPathHasOnePoint()
        {
            // Arrange
            var points = new[] { new SKPoint(0, 0) };

            // Act & Assert
            Assert.ThrowsExactly<ArgumentException>(() => EdgeEnd.FromPath(points, true));
        }

        [TestMethod]
        public void FromPath_ThrowsArgumentException_WhenPathIsNull()
        {
            // Act & Assert
            Assert.ThrowsExactly<ArgumentException>(() => EdgeEnd.FromPath(null, true));
        }

        [TestMethod]
        public void At_CombinesDistancesAlongAndAcrossTheLink_WhenBothAreSet()
        {
            // Arrange
            var end = new EdgeEnd(new SKPoint(10, 10), new SKPoint(1, 0));

            // Act
            var along = end.At(5f);
            var across = end.At(5f, 3f);

            // Assert
            AssertPoint(new SKPoint(15, 10), along);
            AssertPoint(new SKPoint(15, 13), across);
        }

        [TestMethod]
        public void Normal_IsPerpendicularToDirection_WhenCreated()
        {
            // Arrange
            var end = new EdgeEnd(SKPoint.Empty, new SKPoint(0.6f, 0.8f));

            // Act
            var normal = end.Normal;

            // Assert
            var dot = normal.X * end.Direction.X + normal.Y * end.Direction.Y;
            Assert.AreEqual(0f, dot, Tolerance);
            Assert.AreEqual(1f, normal.Length, Tolerance);
        }

        [TestMethod]
        [DataRow(null)]
        [DataRow("")]
        public void MeasureLabel_ReturnsEmptySize_WhenTextIsEmpty(string text)
        {
            // Arrange
            using (var context = new RenderContext(null))
            {
                // Act
                var size = EdgePainter.MeasureLabel(context, text);

                // Assert
                Assert.AreEqual(SKSize.Empty, size);
            }
        }

        [TestMethod]
        public void MeasureLabel_AddsPaddingAroundText_WhenTextIsSet()
        {
            // Arrange
            using (var context = new RenderContext(null))
            {
                // Act
                var size = EdgePainter.MeasureLabel(context, "places");

                // Assert
                Assert.IsGreaterThan(context.MeasureText("places", context.Font), size.Width);
                Assert.IsGreaterThan(context.LineHeight, size.Height);
            }
        }
    }
}
