#if NET8_0_OR_GREATER
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Storage;
using System.Text.RegularExpressions;

namespace MermaidSharp.EntityFrameworkCore.Contexts
{
    /// <summary>
    /// Resolves the database column type of a property, as built by the database provider of the model.
    /// </summary>
    internal static class DatabaseColumnType
    {
        private const string SpaceReplacement = "_";

        private static readonly Regex CharacterSetOrCollationClause = new Regex(
            @"\s+(CHARACTER\s+SET|CHARSET|COLLATE)\s+\S+",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        private static readonly Regex Whitespace = new Regex(@"\s+", RegexOptions.CultureInvariant);

        /// <summary>
        /// Resolves the database column type of the specified property.
        /// </summary>
        /// <param name="property">The Entity Framework Core property mapped to the column.</param>
        /// <returns>
        /// The column type accepted by Mermaid, or <see langword="null"/> when the property has no relational type.
        /// </returns>
        public static string Resolve(IProperty property)
        {
            // The configured column type wins; the provider type mapping is only relational on relational models.
            var columnType = property.FindAnnotation(RelationalAnnotationNames.ColumnType)?.Value as string
                ?? (property.FindTypeMapping() as RelationalTypeMapping)?.StoreType;

            return Normalize(columnType);
        }

        /// <summary>
        /// Converts a database column type into a type accepted by Mermaid entity relationship diagrams.
        /// </summary>
        /// <param name="columnType">The database column type, such as <c>longtext CHARACTER SET utf8mb4</c>.</param>
        /// <returns>
        /// The column type without character set and collation clauses and with spaces replaced by underscores,
        /// or <see langword="null"/> when <paramref name="columnType"/> is null or blank.
        /// </returns>
        public static string Normalize(string columnType)
        {
            if (string.IsNullOrWhiteSpace(columnType))
                return null;

            var type = CharacterSetOrCollationClause.Replace(columnType, string.Empty).Trim();
            return Whitespace.Replace(type, SpaceReplacement);
        }
    }
}
#endif
