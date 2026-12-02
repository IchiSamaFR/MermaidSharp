using MermaidSharp.EntityFrameworkCore.Contexts;
using MermaidSharp.EntityFrameworkCore.Tests.EfCore.DatabaseColumnTypes.Mocks;
using Microsoft.EntityFrameworkCore;

namespace MermaidSharp.EntityFrameworkCore.Tests.EfCore.DatabaseColumnTypes
{
    [TestClass]
    public class DatabaseColumnTypeTests
    {
        private const string MySqlDiagram = @"erDiagram
    Product {
        int Id PK
        datetime(6) CreatedAt
        tinyint(1) IsActive
        varchar(50) Name
        decimal(10,2) Price
    }";

        private const string OracleDiagram = @"erDiagram
    Product {
        NUMBER(10) Id PK
        TIMESTAMP(7) CreatedAt
        BOOLEAN IsActive
        NVARCHAR2(50) Name
        DECIMAL(10,2) Price
    }";

        private const string PostgreSqlDiagram = @"erDiagram
    Product {
        integer Id PK
        timestamp_with_time_zone CreatedAt
        boolean IsActive
        character_varying(50) Name
        numeric(10,2) Price
    }";

        private const string SqliteDiagram = @"erDiagram
    Product {
        INTEGER Id PK
        TEXT CreatedAt
        INTEGER IsActive
        TEXT Name
        TEXT Price
    }";

        private const string SqlServerDiagram = @"erDiagram
    Product {
        int Id PK
        datetime2 CreatedAt
        bit IsActive
        nvarchar(50) Name
        decimal(10,2) Price
    }";

        private const string ClrDiagram = @"erDiagram
    Product {
        Int32 Id PK
        DateTime CreatedAt
        Boolean IsActive
        String Name
        Decimal Price
    }";

        [TestMethod]
        [DataRow(DatabaseProvider.MySql, MySqlDiagram)]
        [DataRow(DatabaseProvider.Oracle, OracleDiagram)]
        [DataRow(DatabaseProvider.PostgreSql, PostgreSqlDiagram)]
        [DataRow(DatabaseProvider.Sqlite, SqliteDiagram)]
        [DataRow(DatabaseProvider.SqlServer, SqlServerDiagram)]
        public void GenerateDiagram_WritesProviderColumnTypes_WhenDatabaseColumnTypesAreUsed(
            string provider, string expected)
        {
            // Arrange
            using var context = new ProductContextMock(DatabaseProvider.CreateOptions<ProductContextMock>(provider));
            var options = new EntityRelationshipDiagramOptions { UseDatabaseColumnTypes = true };

            // Act
            var result = context.ToMermaidEntityDiagram(options).CalculateDiagram();

            // Assert
            Assert.AreEqual(expected, result);
        }

        [TestMethod]
        [DataRow(DatabaseProvider.MySql)]
        [DataRow(DatabaseProvider.Oracle)]
        [DataRow(DatabaseProvider.PostgreSql)]
        [DataRow(DatabaseProvider.Sqlite)]
        [DataRow(DatabaseProvider.SqlServer)]
        public void GenerateDiagram_WritesClrTypes_WhenDatabaseColumnTypesAreNotUsed(string provider)
        {
            // Arrange
            using var context = new ProductContextMock(DatabaseProvider.CreateOptions<ProductContextMock>(provider));

            // Act
            var result = context.ToMermaidEntityDiagram().CalculateDiagram();

            // Assert
            Assert.AreEqual(ClrDiagram, result);
        }

        [TestMethod]
        public void GenerateDiagram_WritesNormalizedConfiguredColumnTypes_WhenColumnTypesAreConfigured()
        {
            // Arrange
            using var context = new ConfiguredColumnTypeContextMock(
                DatabaseProvider.CreateOptions<ConfiguredColumnTypeContextMock>(DatabaseProvider.MySql));
            var options = new EntityRelationshipDiagramOptions { UseDatabaseColumnTypes = true };
            var expected = @"erDiagram
    Product {
        int_unsigned Id PK
        timestamp_with_time_zone(6) CreatedAt
        tinyint(1) IsActive
        varchar(50) Name
        decimal(10,2) Price
    }";

            // Act
            var result = context.ToMermaidEntityDiagram(options).CalculateDiagram();

            // Assert
            Assert.AreEqual(expected, result);
        }

        [TestMethod]
        [DataRow(DatabaseProvider.MySql, "int", "varchar", "decimal", "varchar(50)", "decimal(10,2)")]
        [DataRow(DatabaseProvider.Oracle, "NUMBER(10)", "NVARCHAR2", "DECIMAL", "NVARCHAR2(50)", "DECIMAL(10,2)")]
        // Npgsql keeps a configured string type without its length.
        [DataRow(
            DatabaseProvider.PostgreSql, "integer", "character varying", "numeric",
            "character_varying", "numeric(10,2)")]
        [DataRow(DatabaseProvider.Sqlite, "INTEGER", "TEXT", "TEXT", "TEXT", "TEXT")]
        [DataRow(DatabaseProvider.SqlServer, "int", "nvarchar", "decimal", "nvarchar(50)", "decimal(10,2)")]
        public void GenerateDiagram_WritesColumnTypeFacets_WhenFacetsAreConfiguredApartFromColumnType(
            string provider, string expectedIdType, string stringColumnType, string decimalColumnType,
            string expectedStringType, string expectedDecimalType)
        {
            // Arrange
            using var context = new FacetedColumnTypeContextMock(
                DatabaseProvider.CreateOptions<FacetedColumnTypeContextMock>(provider),
                stringColumnType,
                decimalColumnType);
            var options = new EntityRelationshipDiagramOptions { UseDatabaseColumnTypes = true };
            var expected = string.Format(@"erDiagram
    Product {{
        {0} Id PK
        {1} Name
        {2} Price
    }}", expectedIdType, expectedStringType, expectedDecimalType);

            // Act
            var result = context.ToMermaidEntityDiagram(options).CalculateDiagram();

            // Assert
            Assert.AreEqual(expected, result);
        }

        [TestMethod]
        public void GenerateDiagram_RemovesQuotedValues_WhenColumnTypeIsValueList()
        {
            // Arrange
            using var context = new EnumColumnTypeContextMock(
                DatabaseProvider.CreateOptions<EnumColumnTypeContextMock>(DatabaseProvider.MySql));
            var options = new EntityRelationshipDiagramOptions { UseDatabaseColumnTypes = true };
            var expected = @"erDiagram
    Product {
        int Id PK
        enum Name
    }";

            // Act
            var result = context.ToMermaidEntityDiagram(options).CalculateDiagram();

            // Assert
            Assert.AreEqual(expected, result);
        }

        [TestMethod]
        [DataRow("enum('a)b','c')", "enum")]
        [DataRow("set('a\\'b)','c')", "set")]
        [DataRow("enum('a''b)','c')", "enum")]
        public void Normalize_RemovesQuotedValues_WhenValuesContainParenthesesOrEscapedQuotes(
            string columnType, string expected)
        {
            // Act
            var result = DatabaseColumnType.Normalize(columnType);

            // Assert
            Assert.AreEqual(expected, result);
        }

        [TestMethod]
        public void GenerateDiagram_WritesClrTypes_WhenModelIsNotRelational()
        {
            // Arrange
            var contextOptions = new DbContextOptionsBuilder<ProductContextMock>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            using var context = new ProductContextMock(contextOptions);
            var options = new EntityRelationshipDiagramOptions { UseDatabaseColumnTypes = true };

            // Act
            var result = context.ToMermaidEntityDiagram(options).CalculateDiagram();

            // Assert
            Assert.AreEqual(ClrDiagram, result);
        }
    }
}
