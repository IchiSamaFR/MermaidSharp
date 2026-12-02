using MermaidSharp.Diagrams;
using MermaidSharp.Enums;
using MermaidSharp.Models;
using MermaidSharp.Rendering;
using MermaidSharp.Rendering.Drawing;
using MermaidSharp.Rendering.Options;
using MermaidSharp.Rendering.Renderers;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.IO;

namespace MermaidSharp.Rendering.Tests
{
    [TestClass]
    public class EntityRelationshipRenderTests
    {
        private static EntityRelationshipDiagram CreateDiagram(string title = "")
        {
            var diagram = new EntityRelationshipDiagram(title);
            diagram.Nodes.Add(new EntityRelationNode("Customer", columns: new List<EntityRelationColumn>
            {
                new EntityRelationColumn("Id", "int", RelationConstraintType.PrimaryKey),
                new EntityRelationColumn("Email", "string", RelationConstraintType.UniqueKey, "Login")
            }));
            diagram.Nodes.Add(new EntityRelationNode("Order", columns: new List<EntityRelationColumn>
            {
                new EntityRelationColumn("Id", "int", RelationConstraintType.PrimaryKey),
                new EntityRelationColumn("CustomerId", "int", RelationConstraintType.ForeignKey)
            }));
            diagram.Links.Add(new EntityRelationLink(
                "Customer", "Order", RelationLinkType.ExactlyOne, RelationLinkType.ZeroOrMore, "places"));
            return diagram;
        }

        [TestMethod]
        public void ToPng_ReturnsDecodablePng_WhenDiagramHasEntitiesAndLinks()
        {
            // Arrange
            var diagram = CreateDiagram();

            // Act
            var bytes = diagram.ToPng();

            // Assert
            using (var bitmap = ImageAssert.IsPng(bytes))
            {
                Assert.IsGreaterThan(100, bitmap.Width);
                Assert.IsGreaterThan(100, bitmap.Height);
            }
        }

        [TestMethod]
        public void ToPng_ReturnsImage_WhenDiagramIsEmpty()
        {
            // Arrange
            var diagram = new EntityRelationshipDiagram();

            // Act
            var bytes = diagram.ToPng();

            // Assert
            using (var bitmap = ImageAssert.IsPng(bytes))
            {
                Assert.IsGreaterThanOrEqualTo(1, bitmap.Width);
                Assert.IsGreaterThanOrEqualTo(1, bitmap.Height);
            }
        }

        [TestMethod]
        public void ToPng_DrawsEntity_WhenLinkReferencesUndefinedEntity()
        {
            // Arrange
            var diagram = new EntityRelationshipDiagram();
            diagram.Links.Add(new EntityRelationLink(
                "Customer", "Address", RelationLinkType.ExactlyOne, RelationLinkType.ZeroOrOne));

            // Act
            var svg = ImageAssert.IsSvg(diagram.ToSvg());

            // Assert
            var text = ImageAssert.GetText(svg);
            StringAssert.Contains(text, "Customer");
            StringAssert.Contains(text, "Address");
        }

        [TestMethod]
        public void ToPng_DoublesImageSize_WhenScaleIsDoubled()
        {
            // Arrange
            var diagram = CreateDiagram();

            // Act
            var small = diagram.ToPng(new RenderOptions { Scale = 1f });
            var large = diagram.ToPng(new RenderOptions { Scale = 2f });

            // Assert
            using (var smallBitmap = ImageAssert.IsPng(small))
            using (var largeBitmap = ImageAssert.IsPng(large))
            {
                Assert.AreEqual(smallBitmap.Width * 2, largeBitmap.Width, 2);
                Assert.AreEqual(smallBitmap.Height * 2, largeBitmap.Height, 2);
            }
        }

        [TestMethod]
        public void ToPng_IncreasesHeight_WhenTitleIsSet()
        {
            // Arrange
            var options = new RenderOptions { Scale = 1f };

            // Act
            var withoutTitle = CreateDiagram().ToPng(options);
            var withTitle = CreateDiagram("Shop").ToPng(options);

            // Assert
            using (var withoutTitleBitmap = ImageAssert.IsPng(withoutTitle))
            using (var withTitleBitmap = ImageAssert.IsPng(withTitle))
            {
                Assert.IsGreaterThan(withoutTitleBitmap.Height, withTitleBitmap.Height);
            }
        }

        [TestMethod]
        public void ToPng_UsesThemeBackground_WhenBackgroundColorIsSet()
        {
            // Arrange
            var options = new RenderOptions { Theme = new RenderTheme { BackgroundColor = "#102030" } };

            // Act
            var bytes = CreateDiagram().ToPng(options);

            // Assert
            using (var bitmap = ImageAssert.IsPng(bytes))
            {
                Assert.AreEqual(new SKColor(0x10, 0x20, 0x30), bitmap.GetPixel(0, 0));
            }
        }

        [TestMethod]
        public void ToPng_ThrowsArgumentNullException_WhenDiagramIsNull()
        {
            // Arrange
            EntityRelationshipDiagram diagram = null;

            // Act & Assert
            Assert.ThrowsExactly<ArgumentNullException>(() => diagram.ToPng());
        }

        [TestMethod]
        [DataRow(0f)]
        [DataRow(-1f)]
        public void ToPng_ThrowsArgumentOutOfRangeException_WhenScaleIsNotPositive(float scale)
        {
            // Arrange
            var options = new RenderOptions { Scale = scale };

            // Act & Assert
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => CreateDiagram().ToPng(options));
        }

        [TestMethod]
        public void ToPng_ThrowsArgumentException_WhenThemeColorIsInvalid()
        {
            // Arrange
            var options = new RenderOptions { Theme = new RenderTheme { LineColor = "not a color" } };

            // Act & Assert
            Assert.ThrowsExactly<ArgumentException>(() => CreateDiagram().ToPng(options));
        }

        [TestMethod]
        public void ToSvg_ContainsEntitiesColumnsAndLabels()
        {
            // Arrange
            var diagram = CreateDiagram("Shop");

            // Act
            var svg = ImageAssert.IsSvg(diagram.ToSvg());

            // Assert
            var text = ImageAssert.GetText(svg);
            StringAssert.Contains(text, "Shop");
            StringAssert.Contains(text, "Customer");
            StringAssert.Contains(text, "CustomerId");
            StringAssert.Contains(text, "UK");
            StringAssert.Contains(text, "Login");
            StringAssert.Contains(text, "places");
        }

        [TestMethod]
        public void ToSvg_UsesEntityText_WhenAliasIsSet()
        {
            // Arrange
            var diagram = new EntityRelationshipDiagram();
            diagram.Nodes.Add(new EntityRelationNode("tbl_customer", "Customer"));

            // Act
            var svg = ImageAssert.IsSvg(diagram.ToSvg());

            // Assert
            var text = ImageAssert.GetText(svg);
            StringAssert.Contains(text, "Customer");
            Assert.DoesNotContain("tbl_customer", text);
        }

        [TestMethod]
        public void SavePng_WritesPngFile_WhenPathIsValid()
        {
            // Arrange
            var path = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + ".png");

            try
            {
                // Act
                CreateDiagram().SavePng(path);

                // Assert
                using (var bitmap = ImageAssert.IsPng(File.ReadAllBytes(path)))
                {
                    Assert.IsGreaterThan(0, bitmap.Width);
                }
            }
            finally
            {
                File.Delete(path);
            }
        }

        [TestMethod]
        public void SaveSvg_WritesSvgFile_WhenPathIsValid()
        {
            // Arrange
            var path = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + ".svg");

            try
            {
                // Act
                CreateDiagram().SaveSvg(path);

                // Assert
                ImageAssert.IsSvg(File.ReadAllText(path));
            }
            finally
            {
                File.Delete(path);
            }
        }

        [TestMethod]
        public void SavePng_ThrowsArgumentNullException_WhenPathIsNull()
        {
            // Act & Assert
            Assert.ThrowsExactly<ArgumentNullException>(() => CreateDiagram().SavePng(null));
        }

        [TestMethod]
        public void WritePng_ThrowsArgumentNullException_WhenStreamIsNull()
        {
            // Act & Assert
            Assert.ThrowsExactly<ArgumentNullException>(() => CreateDiagram().WritePng(null));
        }

        [TestMethod]
        public void WritePng_WritesPngToStream_WhenStreamIsWritable()
        {
            // Arrange
            using (var stream = new MemoryStream())
            {
                // Act
                CreateDiagram().WritePng(stream);

                // Assert
                ImageAssert.IsPng(stream.ToArray()).Dispose();
            }
        }

        [TestMethod]
        public void WriteSvg_ThrowsArgumentNullException_WhenStreamIsNull()
        {
            // Act & Assert
            Assert.ThrowsExactly<ArgumentNullException>(() => CreateDiagram().WriteSvg(null));
        }

        [TestMethod]
        public void SaveSvg_ThrowsArgumentNullException_WhenPathIsNull()
        {
            // Act & Assert
            Assert.ThrowsExactly<ArgumentNullException>(() => CreateDiagram().SaveSvg(null));
        }

        [TestMethod]
        [DataRow(RelationLinkType.ExactlyOne, RelationLinkType.ExactlyOne)]
        [DataRow(RelationLinkType.ZeroOrOne, RelationLinkType.ZeroOrMore)]
        [DataRow(RelationLinkType.OneOrMore, RelationLinkType.ZeroOrOne)]
        [DataRow(RelationLinkType.ZeroOrMore, RelationLinkType.OneOrMore)]
        public void ToPng_ReturnsImage_ForEveryCardinality(RelationLinkType source, RelationLinkType destination)
        {
            // Arrange
            var diagram = new EntityRelationshipDiagram();
            diagram.Links.Add(new EntityRelationLink("A", "B", source, destination));

            // Act
            var bytes = diagram.ToPng();

            // Assert
            ImageAssert.IsPng(bytes).Dispose();
        }

        [TestMethod]
        public void ToPng_ReturnsImage_WhenLinkIsSelfReferencing()
        {
            // Arrange
            var diagram = new EntityRelationshipDiagram();
            diagram.Links.Add(new EntityRelationLink(
                "Employee", "Employee", RelationLinkType.ZeroOrMore, RelationLinkType.ZeroOrOne, "manages"));

            // Act
            var bytes = diagram.ToPng();

            // Assert
            ImageAssert.IsPng(bytes).Dispose();
        }

        [TestMethod]
        public void ToPng_ReturnsImage_WhenColumnsAreNull()
        {
            // Arrange
            var diagram = new EntityRelationshipDiagram();
            diagram.Nodes.Add(new EntityRelationNode("Customer") { Columns = null });

            // Act
            var bytes = diagram.ToPng();

            // Assert
            ImageAssert.IsPng(bytes).Dispose();
        }

        [TestMethod]
        public void ToPng_FillsEntityHeader_WithNodeFillColor()
        {
            // Arrange
            var fill = new SKColor(0x00, 0xC0, 0x00);
            var options = new RenderOptions { Scale = 1f, Theme = new RenderTheme { NodeFillColor = "#00C000" } };

            // Act
            var bytes = CreateDiagram().ToPng(options);

            // Assert
            using (var bitmap = ImageAssert.IsPng(bytes))
            {
                Assert.IsGreaterThan(0, ImageAssert.CountPixels(bitmap, fill));
            }
        }

        [TestMethod]
        public void ToPng_AlternatesRowColors_WhenEntityHasSeveralColumns()
        {
            // Arrange
            var evenFill = new SKColor(0xC0, 0x00, 0x00);
            var options = new RenderOptions { Scale = 1f, Theme = new RenderTheme { RowEvenFillColor = "#C00000" } };
            var oneColumn = new EntityRelationshipDiagram();
            oneColumn.Nodes.Add(new EntityRelationNode(
                "Customer", columns: new List<EntityRelationColumn> { new EntityRelationColumn("Id", "int") }));

            // Act
            var withOneColumn = oneColumn.ToPng(options);
            var withTwoColumns = CreateDiagram().ToPng(options);

            // Assert
            using (var oneColumnBitmap = ImageAssert.IsPng(withOneColumn))
            using (var twoColumnsBitmap = ImageAssert.IsPng(withTwoColumns))
            {
                Assert.AreEqual(0, ImageAssert.CountPixels(oneColumnBitmap, evenFill));
                Assert.IsGreaterThan(0, ImageAssert.CountPixels(twoColumnsBitmap, evenFill));
            }
        }

        [TestMethod]
        public void ToPng_AddsPaddingOnEachSide_WhenPaddingIsSet()
        {
            // Arrange
            var diagram = CreateDiagram();

            // Act
            var withoutPadding = diagram.ToPng(new RenderOptions { Scale = 1f, Padding = 0f });
            var withPadding = diagram.ToPng(new RenderOptions { Scale = 1f, Padding = 50f });

            // Assert
            using (var withoutPaddingBitmap = ImageAssert.IsPng(withoutPadding))
            using (var withPaddingBitmap = ImageAssert.IsPng(withPadding))
            {
                Assert.AreEqual(withoutPaddingBitmap.Width + 100, withPaddingBitmap.Width, 1);
                Assert.AreEqual(withoutPaddingBitmap.Height + 100, withPaddingBitmap.Height, 1);
            }
        }

        [TestMethod]
        public void ToPng_ReturnsLargerImage_WhenFontSizeIsLarger()
        {
            // Arrange
            var diagram = CreateDiagram();

            // Act
            var small = diagram.ToPng(new RenderOptions { Scale = 1f, FontSize = 10f });
            var large = diagram.ToPng(new RenderOptions { Scale = 1f, FontSize = 24f });

            // Assert
            using (var smallBitmap = ImageAssert.IsPng(small))
            using (var largeBitmap = ImageAssert.IsPng(large))
            {
                Assert.IsGreaterThan(smallBitmap.Width, largeBitmap.Width);
                Assert.IsGreaterThan(smallBitmap.Height, largeBitmap.Height);
            }
        }

        [TestMethod]
        public void ToPng_ScalesEmptyEntityHeight_WhenFontSizeIsLarge()
        {
            // Arrange
            var diagram = new EntityRelationshipDiagram();
            diagram.Nodes.Add(new EntityRelationNode("Entity"));
            var options = new RenderOptions { Scale = 1f, Padding = 0f, FontSize = 200f };

            // Act
            var bytes = diagram.ToPng(options);

            // Assert
            using (var bitmap = ImageAssert.IsPng(bytes))
            {
                Assert.IsGreaterThan(200, bitmap.Height);
            }
        }

        [TestMethod]
        public void ToPng_WidensImage_WhenTitleIsWiderThanDiagram()
        {
            // Arrange
            var diagram = new EntityRelationshipDiagram(new string('W', 80));
            diagram.Nodes.Add(new EntityRelationNode("A"));
            var options = new RenderOptions { Scale = 1f };

            // Act
            var bytes = diagram.ToPng(options);

            // Assert
            using (var bitmap = ImageAssert.IsPng(bytes))
            using (var context = new RenderContext(options))
            {
                var titleWidth = context.MeasureText(diagram.Title, context.TitleFont);
                Assert.IsGreaterThanOrEqualTo((int)titleWidth, bitmap.Width);
            }
        }

        [TestMethod]
        public void ToPng_ReturnsSameBytes_WhenCalledTwice()
        {
            // Arrange
            var diagram = CreateDiagram();

            // Act
            var first = diagram.ToPng();
            var second = diagram.ToPng();

            // Assert
            CollectionAssert.AreEqual(first, second);
        }

        [TestMethod]
        [DataRow(RelationConstraintType.None, "")]
        [DataRow(RelationConstraintType.PrimaryKey, "PK")]
        [DataRow(RelationConstraintType.PrimaryKeyForeignKey, "PK, FK")]
        [DataRow(RelationConstraintType.PrimaryKeyForeignKeyUniqueKey, "PK, FK, UK")]
        public void FormatKeys_ReturnsMermaidKeys_ForConstraintType(RelationConstraintType keyType, string expected)
        {
            // Act
            var result = EntityRelationshipRenderer.FormatKeys(keyType);

            // Assert
            Assert.AreEqual(expected, result);
        }
    }
}
