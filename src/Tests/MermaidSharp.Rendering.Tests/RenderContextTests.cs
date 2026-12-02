using MermaidSharp.Rendering.Drawing;
using MermaidSharp.Rendering.Options;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using SkiaSharp;
using System;

namespace MermaidSharp.Rendering.Tests
{
    [TestClass]
    public class RenderContextTests
    {
        [TestMethod]
        public void RenderOptions_HasMermaidLikeDefaults_WhenCreated()
        {
            // Act
            var options = new RenderOptions();

            // Assert
            Assert.AreEqual(RenderOptions.DefaultScale, options.Scale);
            Assert.AreEqual(RenderOptions.DefaultPadding, options.Padding);
            Assert.AreEqual(RenderOptions.DefaultFontSize, options.FontSize);
            Assert.AreEqual(RenderOptions.DefaultFontFamily, options.FontFamily);
            Assert.IsNotNull(options.Theme);
            Assert.AreEqual("#ECECFF", options.Theme.NodeFillColor);
            Assert.AreEqual("#9370DB", options.Theme.NodeBorderColor);
        }

        [TestMethod]
        public void Constructor_UsesDefaultOptions_WhenOptionsIsNull()
        {
            // Act
            using (var context = new RenderContext(null))
            {
                // Assert
                Assert.IsNotNull(context.Options);
                Assert.AreEqual(RenderOptions.DefaultScale, context.Options.Scale);
                Assert.AreEqual(SKColors.White, context.Background);
            }
        }

        [TestMethod]
        public void Constructor_UsesDefaultTheme_WhenThemeIsNull()
        {
            // Arrange
            var options = new RenderOptions { Theme = null };

            // Act
            using (var context = new RenderContext(options))
            {
                // Assert
                Assert.AreEqual(SKColor.Parse("#ECECFF"), context.NodeFill.Color);
                Assert.AreEqual(SKColor.Parse("#333333"), context.LinePaint.Color);
            }
        }

        [TestMethod]
        public void Constructor_AppliesThemeColors_WhenThemeIsSet()
        {
            // Arrange
            var options = new RenderOptions
            {
                Theme = new RenderTheme { NodeFillColor = "#112233", LineColor = "#445566", TextColor = "#778899" }
            };

            // Act
            using (var context = new RenderContext(options))
            {
                // Assert
                Assert.AreEqual(new SKColor(0x11, 0x22, 0x33), context.NodeFill.Color);
                Assert.AreEqual(new SKColor(0x44, 0x55, 0x66), context.LinePaint.Color);
                Assert.AreEqual(new SKColor(0x44, 0x55, 0x66), context.DashedLinePaint.Color);
                Assert.AreEqual(new SKColor(0x77, 0x88, 0x99), context.TextPaint.Color);
            }
        }

        [TestMethod]
        public void Constructor_SetsDashEffectOnDashedPaintOnly_WhenCreated()
        {
            // Act
            using (var context = new RenderContext(null))
            {
                // Assert
                Assert.IsNotNull(context.DashedLinePaint.PathEffect);
                Assert.IsNull(context.LinePaint.PathEffect);
            }
        }

        [TestMethod]
        [DataRow(0f)]
        [DataRow(-1f)]
        [DataRow(float.NaN)]
        [DataRow(float.PositiveInfinity)]
        public void Constructor_ThrowsArgumentOutOfRangeException_WhenScaleIsInvalid(float scale)
        {
            // Arrange
            var options = new RenderOptions { Scale = scale };

            // Act & Assert
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new RenderContext(options));
        }

        [TestMethod]
        [DataRow(0f)]
        [DataRow(-2f)]
        [DataRow(float.NaN)]
        [DataRow(float.PositiveInfinity)]
        public void Constructor_ThrowsArgumentOutOfRangeException_WhenFontSizeIsInvalid(float fontSize)
        {
            // Arrange
            var options = new RenderOptions { FontSize = fontSize };

            // Act & Assert
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new RenderContext(options));
        }

        [TestMethod]
        [DataRow(-1f)]
        [DataRow(float.NaN)]
        [DataRow(float.PositiveInfinity)]
        public void Constructor_ThrowsArgumentOutOfRangeException_WhenPaddingIsInvalid(float padding)
        {
            // Arrange
            var options = new RenderOptions { Padding = padding };

            // Act & Assert
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new RenderContext(options));
        }

        [TestMethod]
        public void Constructor_AcceptsZeroPadding_WhenPaddingIsZero()
        {
            // Arrange
            var options = new RenderOptions { Padding = 0f };

            // Act
            using (var context = new RenderContext(options))
            {
                // Assert
                Assert.AreEqual(0f, context.Options.Padding);
            }
        }

        [TestMethod]
        [DataRow(nameof(RenderTheme.BackgroundColor))]
        [DataRow(nameof(RenderTheme.NodeFillColor))]
        [DataRow(nameof(RenderTheme.NodeBorderColor))]
        [DataRow(nameof(RenderTheme.RowOddFillColor))]
        [DataRow(nameof(RenderTheme.RowEvenFillColor))]
        [DataRow(nameof(RenderTheme.LineColor))]
        [DataRow(nameof(RenderTheme.TextColor))]
        [DataRow(nameof(RenderTheme.LabelBackgroundColor))]
        [DataRow(nameof(RenderTheme.GroupFillColor))]
        [DataRow(nameof(RenderTheme.GroupBorderColor))]
        public void Constructor_ThrowsArgumentException_WhenThemeColorIsEmpty(string propertyName)
        {
            // Arrange
            var theme = new RenderTheme();
            typeof(RenderTheme).GetProperty(propertyName).SetValue(theme, string.Empty);
            var options = new RenderOptions { Theme = theme };

            // Act
            var exception = Assert.ThrowsExactly<ArgumentException>(() => new RenderContext(options));

            // Assert
            StringAssert.Contains(exception.Message, propertyName);
        }

        [TestMethod]
        [DataRow("#FFF")]
        [DataRow("#FFFFFF")]
        [DataRow("#80FFFFFF")]
        public void Constructor_AcceptsHexadecimalColors_ForEverySupportedLength(string color)
        {
            // Arrange
            var options = new RenderOptions { Theme = new RenderTheme { BackgroundColor = color } };

            // Act
            using (var context = new RenderContext(options))
            {
                // Assert
                Assert.AreEqual(SKColor.Parse(color), context.Background);
            }
        }

        [TestMethod]
        [DataRow(null)]
        [DataRow("")]
        [DataRow("Font That Does Not Exist 42")]
        public void Constructor_FallsBackToDefaultFont_WhenFontFamilyIsMissing(string fontFamily)
        {
            // Arrange
            var options = new RenderOptions { FontFamily = fontFamily };

            // Act
            using (var context = new RenderContext(options))
            {
                // Assert
                Assert.IsNotNull(context.Font.Typeface);
                Assert.IsGreaterThan(0f, context.MeasureText("Customer", context.Font));
            }
        }

        [TestMethod]
        public void Constructor_ComputesLineHeightFromFontSize_WhenFontSizeIsSet()
        {
            // Arrange
            var options = new RenderOptions { FontSize = 20f };

            // Act
            using (var context = new RenderContext(options))
            {
                // Assert
                Assert.AreEqual(20f, context.Font.Size);
                Assert.AreEqual(20f, context.BoldFont.Size);
                Assert.IsGreaterThan(20f, context.TitleFont.Size);
                Assert.IsGreaterThan(20f, context.LineHeight);
            }
        }

        [TestMethod]
        [DataRow(null)]
        [DataRow("")]
        public void MeasureText_ReturnsZero_WhenTextIsEmpty(string text)
        {
            // Arrange
            using (var context = new RenderContext(null))
            {
                // Act
                var width = context.MeasureText(text, context.Font);

                // Assert
                Assert.AreEqual(0f, width);
            }
        }

        [TestMethod]
        public void MeasureText_ReturnsLargerWidth_WhenTextIsLonger()
        {
            // Arrange
            using (var context = new RenderContext(null))
            {
                // Act
                var shortWidth = context.MeasureText("Id", context.Font);
                var longWidth = context.MeasureText("CustomerIdentifier", context.Font);

                // Assert
                Assert.IsGreaterThan(shortWidth, longWidth);
            }
        }

        [TestMethod]
        public void MeasureText_ReturnsLargerWidth_WhenFontSizeIsLarger()
        {
            // Arrange
            using (var small = new RenderContext(new RenderOptions { FontSize = 10f }))
            using (var large = new RenderContext(new RenderOptions { FontSize = 30f }))
            {
                // Act
                var smallWidth = small.MeasureText("Customer", small.Font);
                var largeWidth = large.MeasureText("Customer", large.Font);

                // Assert
                Assert.IsGreaterThan(smallWidth, largeWidth);
            }
        }
    }
}
