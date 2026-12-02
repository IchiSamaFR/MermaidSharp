using MermaidSharp.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Data.Entity;

namespace MermaidSharp.EntityFrameworkCore.Tests.Ef6
{
    [TestClass]
    public class ArgumentValidationTests
    {
        [TestMethod]
        public void ToMermaidEntityDiagram_Throws_WhenContextIsNull()
        {
            Assert.ThrowsExactly<ArgumentNullException>(() => ((DbContext)null).ToMermaidEntityDiagram());
        }
    }
}
