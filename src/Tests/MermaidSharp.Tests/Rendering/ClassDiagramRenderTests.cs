using MermaidSharp.Diagrams;
using MermaidSharp.Enums;
using MermaidSharp.Models;
using MermaidSharp.Rendering;
using MermaidSharp.Rendering.Renderers;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MermaidSharp.Tests.Rendering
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
        public void ToPng_ThrowsArgumentNullException_WhenDiagramIsNull()
        {
            // Arrange
            ClassDiagram diagram = null;

            // Act & Assert
            Assert.ThrowsExactly<ArgumentNullException>(() => diagram.ToPng());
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
    }
}
