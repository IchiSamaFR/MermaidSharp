using MermaidSharp.AutoDiagram.Diagrams;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace MermaidSharp.AutoDiagram.Tests.Flowcharts
{
    [TestClass]
    public class FlowchartExtensionTests
    {
        [TestMethod]
        public void ToMermaidFlowchartDiagram_VisibilityOptions_RespectsPropertyAndMethodVisibility()
        {
            // Arrange
            var assemblies = new[] { typeof(FlowchartExtensionTests).Assembly, typeof(FlowchartDiagramExtension).Assembly };

            // Act
            var diagram = assemblies.ToMermaidFlowchartDiagram();
            var result = diagram.CalculateDiagram();

            // Assert
            Assert.IsNotNull(result);
            StringAssert.Contains(result, "flowchart LR");
            StringAssert.Contains(result, "subgraph Project");
            StringAssert.Contains(result, "MermaidSharp.AutoDiagram.Tests[MermaidSharp.AutoDiagram.Tests]");
            StringAssert.Contains(result, "MermaidSharp.AutoDiagram[MermaidSharp.AutoDiagram]");
            StringAssert.Contains(result, "MermaidSharp.AutoDiagram.Tests-->MermaidSharp.AutoDiagram");
            StringAssert.Contains(result, "MermaidSharp.AutoDiagram-->MermaidSharp");
        }

        [TestMethod]
        public void ToMermaidFlowchartDiagram_WritesAssemblyOnce_WhenAssemblyIsGivenTwice()
        {
            // Arrange
            var assembly = typeof(FlowchartExtensionTests).Assembly;
            var expected = new[] { assembly }.ToMermaidFlowchartDiagram().CalculateDiagram();

            // Act
            var result = new[] { assembly, assembly }.ToMermaidFlowchartDiagram().CalculateDiagram();

            // Assert
            Assert.AreEqual(expected, result);
        }
    }
}
