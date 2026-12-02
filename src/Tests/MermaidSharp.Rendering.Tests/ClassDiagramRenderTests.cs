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
using System.Linq;

namespace MermaidSharp.Rendering.Tests
{
    [TestClass]
    public class ClassDiagramRenderTests
    {
        private static ClassDiagram CreateDiagram()
        {
            var diagram = new ClassDiagram("Animals");
            diagram.Namespaces.Add(new ClassNamespace("Zoo", new List<ClassNode>
            {
                new ClassNode(
                    "Animal",
                    properties: new List<ClassProperty>
                    {
                        new ClassProperty("Age", "int", ClassPropertyVisibility.Public)
                    },
                    methods: new List<ClassMethod> { new ClassMethod("IsMammal", "bool") }),
                new ClassNode("Duck")
            }));
            diagram.Nodes.Add(new ClassNode("Repository", "T"));
            diagram.Links.Add(new ClassLink("Animal", "Duck", ClassLinkType.Inheritance));
            diagram.Links.Add(new ClassLink("Repository", "Animal", ClassLinkType.Aggregation, "stores"));
            return diagram;
        }

        [TestMethod]
        public void ToPng_ReturnsDecodablePng_WhenDiagramHasNamespacesAndLinks()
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
            var diagram = new ClassDiagram();

            // Act
            var bytes = diagram.ToPng();

            // Assert
            ImageAssert.IsPng(bytes).Dispose();
        }

        [TestMethod]
        [DataRow(ClassLinkType.Inheritance)]
        [DataRow(ClassLinkType.Composition)]
        [DataRow(ClassLinkType.Aggregation)]
        [DataRow(ClassLinkType.Association)]
        [DataRow(ClassLinkType.SolidLink)]
        [DataRow(ClassLinkType.Dependency)]
        [DataRow(ClassLinkType.Realization)]
        [DataRow(ClassLinkType.DashedLink)]
        public void ToPng_ReturnsImage_ForEveryLinkType(ClassLinkType linkType)
        {
            // Arrange
            var diagram = new ClassDiagram();
            diagram.Links.Add(new ClassLink("Source", "Target", linkType));

            // Act
            var bytes = diagram.ToPng();

            // Assert
            ImageAssert.IsPng(bytes).Dispose();
        }

        [TestMethod]
        public void ToPng_ReturnsImage_WhenLinkIsSelfReferencing()
        {
            // Arrange
            var diagram = new ClassDiagram();
            diagram.Nodes.Add(new ClassNode("Node"));
            diagram.Links.Add(new ClassLink("Node", "Node", ClassLinkType.Association, "parent"));

            // Act
            var bytes = diagram.ToPng();

            // Assert
            ImageAssert.IsPng(bytes).Dispose();
        }

        [TestMethod]
        public void ToSvg_ContainsClassesMembersNamespacesAndLabels()
        {
            // Arrange
            var diagram = CreateDiagram();

            // Act
            var svg = ImageAssert.IsSvg(diagram.ToSvg());

            // Assert
            var text = ImageAssert.GetText(svg);
            StringAssert.Contains(text, "Animals");
            StringAssert.Contains(text, "Zoo");
            StringAssert.Contains(text, "Repository<T>");
            StringAssert.Contains(text, "+int Age");
            StringAssert.Contains(text, "+IsMammal() bool");
            StringAssert.Contains(text, "stores");
        }

        [TestMethod]
        public void ToSvg_DrawsClassOnce_WhenClassIsInNamespaceAndNodes()
        {
            // Arrange
            var diagram = new ClassDiagram();
            diagram.Namespaces.Add(new ClassNamespace("Zoo", new List<ClassNode> { new ClassNode("Animal") }));
            diagram.Nodes.Add(new ClassNode("Animal"));

            // Act
            var svg = ImageAssert.IsSvg(diagram.ToSvg());

            // Assert
            var count = ImageAssert.GetText(svg).Split('\n').Count(t => t == "Animal");
            Assert.AreEqual(1, count);
        }

        [TestMethod]
        public void ToSvg_MergesMembers_WhenClassIsDefinedInNamespaceAndNodes()
        {
            // Arrange
            var diagram = new ClassDiagram();
            diagram.Namespaces.Add(new ClassNamespace("Zoo", new List<ClassNode> { new ClassNode("Animal") }));
            diagram.Nodes.Add(new ClassNode(
                "Animal",
                properties: new List<ClassProperty>
                {
                    new ClassProperty("Age", "int", ClassPropertyVisibility.Public)
                }));

            // Act
            var svg = ImageAssert.IsSvg(diagram.ToSvg());

            // Assert
            StringAssert.Contains(ImageAssert.GetText(svg), "+int Age");
        }

        [TestMethod]
        public void ToPng_WidensNamespace_WhenTitleIsLongerThanItsClasses()
        {
            // Arrange
            var namespaceName = new string('W', 80);
            var diagram = new ClassDiagram();
            diagram.Namespaces.Add(new ClassNamespace(
                namespaceName, new List<ClassNode> { new ClassNode("A") }));
            var options = new RenderOptions { Scale = 1f, Padding = 0f };

            // Act
            var bytes = diagram.ToPng(options);

            // Assert
            using (var bitmap = ImageAssert.IsPng(bytes))
            using (var context = new RenderContext(options))
            {
                Assert.IsGreaterThanOrEqualTo(
                    (int)context.MeasureText(namespaceName, context.BoldFont), bitmap.Width);
            }
        }

        [TestMethod]
        public void ToPng_ThrowsArgumentNullException_WhenDiagramIsNull()
        {
            // Arrange
            ClassDiagram diagram = null;

            // Act & Assert
            Assert.ThrowsExactly<ArgumentNullException>(() => diagram.ToPng());
        }

        [TestMethod]
        public void ToPng_DrawsGroup_WhenNamespaceHasClasses()
        {
            // Arrange
            var groupFill = new SKColor(0x00, 0xC0, 0xC0);
            var options = new RenderOptions { Scale = 1f, Theme = new RenderTheme { GroupFillColor = "#00C0C0" } };
            var withoutNamespace = new ClassDiagram();
            withoutNamespace.Nodes.Add(new ClassNode("Animal"));

            // Act
            var withGroup = CreateDiagram().ToPng(options);
            var withoutGroup = withoutNamespace.ToPng(options);

            // Assert
            using (var withGroupBitmap = ImageAssert.IsPng(withGroup))
            using (var withoutGroupBitmap = ImageAssert.IsPng(withoutGroup))
            {
                Assert.IsGreaterThan(0, ImageAssert.CountPixels(withGroupBitmap, groupFill));
                Assert.AreEqual(0, ImageAssert.CountPixels(withoutGroupBitmap, groupFill));
            }
        }

        [TestMethod]
        public void ToSvg_SkipsNamespace_WhenNamespaceHasNoClass()
        {
            // Arrange
            var diagram = new ClassDiagram();
            diagram.Namespaces.Add(new ClassNamespace("Empty"));
            diagram.Nodes.Add(new ClassNode("Animal"));

            // Act
            var svg = ImageAssert.IsSvg(diagram.ToSvg());

            // Assert
            Assert.DoesNotContain("Empty", ImageAssert.GetText(svg));
        }

        [TestMethod]
        public void ToPng_FillsCompositionDiamond_WhileAggregationDiamondIsHollow()
        {
            // Arrange
            var lineColor = new SKColor(0xC0, 0x00, 0x00);
            var options = new RenderOptions { Scale = 2f, Theme = new RenderTheme { LineColor = "#C00000" } };
            var composition = new ClassDiagram();
            composition.Links.Add(new ClassLink("Car", "Wheel", ClassLinkType.Composition));
            var aggregation = new ClassDiagram();
            aggregation.Links.Add(new ClassLink("Car", "Wheel", ClassLinkType.Aggregation));

            // Act
            var compositionBytes = composition.ToPng(options);
            var aggregationBytes = aggregation.ToPng(options);

            // Assert
            using (var compositionBitmap = ImageAssert.IsPng(compositionBytes))
            using (var aggregationBitmap = ImageAssert.IsPng(aggregationBytes))
            {
                Assert.IsGreaterThan(
                    ImageAssert.CountPixels(aggregationBitmap, lineColor),
                    ImageAssert.CountPixels(compositionBitmap, lineColor));
            }
        }

        [TestMethod]
        public void ToPng_ReturnsLargerImage_WhenClassHasMembers()
        {
            // Arrange
            var options = new RenderOptions { Scale = 1f };
            var empty = new ClassDiagram();
            empty.Nodes.Add(new ClassNode("Animal"));
            var withMembers = new ClassDiagram();
            withMembers.Nodes.Add(new ClassNode(
                "Animal",
                properties: new List<ClassProperty> { new ClassProperty("Age", "int", ClassPropertyVisibility.Public) },
                methods: new List<ClassMethod> { new ClassMethod("IsMammal", "bool") }));

            // Act
            var emptyBytes = empty.ToPng(options);
            var withMembersBytes = withMembers.ToPng(options);

            // Assert
            using (var emptyBitmap = ImageAssert.IsPng(emptyBytes))
            using (var withMembersBitmap = ImageAssert.IsPng(withMembersBytes))
            {
                Assert.IsGreaterThan(emptyBitmap.Height, withMembersBitmap.Height);
            }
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
                ImageAssert.IsPng(File.ReadAllBytes(path)).Dispose();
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
                StringAssert.Contains(ImageAssert.GetText(ImageAssert.IsSvg(File.ReadAllText(path))), "Animal");
            }
            finally
            {
                File.Delete(path);
            }
        }

        [TestMethod]
        public void WritePng_ThrowsArgumentNullException_WhenStreamIsNull()
        {
            // Act & Assert
            Assert.ThrowsExactly<ArgumentNullException>(() => CreateDiagram().WritePng(null));
        }

        [TestMethod]
        public void WriteSvg_WritesSvgToStream_WhenStreamIsWritable()
        {
            // Arrange
            using (var stream = new MemoryStream())
            {
                // Act
                CreateDiagram().WriteSvg(stream);

                // Assert
                ImageAssert.IsSvg(System.Text.Encoding.UTF8.GetString(stream.ToArray()));
            }
        }

        [TestMethod]
        public void FormatMethod_OmitsReturnType_WhenReturnTypeIsEmpty()
        {
            // Arrange
            var method = new ClassMethod("Swim", visibility: ClassPropertyVisibility.Private);

            // Act
            var result = ClassDiagramRenderer.FormatMethod(method);

            // Assert
            Assert.AreEqual("-Swim()", result);
        }

        [TestMethod]
        public void FormatProperty_OmitsType_WhenTypeIsEmpty()
        {
            // Act
            var result = ClassDiagramRenderer.FormatProperty(
                new ClassProperty("Name", string.Empty, ClassPropertyVisibility.None));

            // Assert
            Assert.AreEqual("Name", result);
        }

        [TestMethod]
        [DataRow("", "Animal")]
        [DataRow("T", "Animal<T>")]
        public void FormatTitle_AppendsGenericType_WhenTypeIsSet(string type, string expected)
        {
            // Act
            var result = ClassDiagramRenderer.FormatTitle(new ClassNode("Animal", type));

            // Assert
            Assert.AreEqual(expected, result);
        }

        [TestMethod]
        [DataRow(ClassPropertyVisibility.None, "int Age")]
        [DataRow(ClassPropertyVisibility.Public, "+int Age")]
        [DataRow(ClassPropertyVisibility.Private, "-int Age")]
        [DataRow(ClassPropertyVisibility.Protected, "#int Age")]
        [DataRow(ClassPropertyVisibility.Internal, "~int Age")]
        public void FormatProperty_PrefixesVisibility_ForEveryVisibility(
            ClassPropertyVisibility visibility, string expected)
        {
            // Act
            var result = ClassDiagramRenderer.FormatProperty(new ClassProperty("Age", "int", visibility));

            // Assert
            Assert.AreEqual(expected, result);
        }

        [TestMethod]
        public void FormatMethod_ListsParametersAndReturnType_WhenBothAreSet()
        {
            // Arrange
            var method = new ClassMethod(
                "Find",
                "User",
                ClassPropertyVisibility.Public,
                new List<ClassMethodParam> { new ClassMethodParam("id", "int"), new ClassMethodParam("name") });

            // Act
            var result = ClassDiagramRenderer.FormatMethod(method);

            // Assert
            Assert.AreEqual("+Find(int id, name) User", result);
        }

        [TestMethod]
        public void ToPng_RendersLargeDiagram_WithManyClassesAndMembers()
        {
            // Arrange
            var options = new RenderOptions { Scale = 1f };
            var diagram = new ClassDiagram();

            const int classCount = 60;
            for (int i = 0; i < classCount; i++)
            {
                // Nombre de membres variable : 0 à 24 propriétés, 0 à 14 méthodes
                var properties = new List<ClassProperty>();
                for (int p = 0; p < i % 25; p++)
                {
                    properties.Add(new ClassProperty("Property" + p, p % 2 == 0 ? "int" : "Dictionary<string, List<int>>", ClassPropertyVisibility.Public));
                }

                var methods = new List<ClassMethod>();
                for (int m = 0; m < i % 15; m++)
                {
                    methods.Add(new ClassMethod("Method" + m, m % 2 == 0 ? "bool" : "Task<IEnumerable<string>>"));
                }

                // Noms courts, longs, avec caractères spéciaux
                string name = i % 10 == 0
                    ? "AVeryLongClassNameThatShouldStressTextMeasurementAndNodeWidth_" + i
                    : i % 7 == 0
                        ? "Générique<T" + i + ">"
                        : "Class" + i;

                diagram.Nodes.Add(new ClassNode(name, properties: properties, methods: methods));
            }

            // Act
            var bytes = diagram.ToPng(options);
            File.WriteAllBytes("large.png", bytes);

            // Assert
            using (var bitmap = ImageAssert.IsPng(bytes))
            {
                Assert.IsGreaterThan(0, bitmap.Width);
                Assert.IsGreaterThan(0, bitmap.Height);
            }
        }
    }
}
