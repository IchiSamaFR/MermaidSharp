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

        // Value lists such as MySQL enum('a','b') or set('a','b'): Mermaid does not accept quoted values.
        // At least one quoted value is required, so that facets such as (50) or (10,2) are kept.
        private static readonly Regex QuotedValueList = new Regex(
            @"\s*\((?:[^()'""]*(?:'(?:''|\\.|[^'\\])*'|""(?:""""|\\.|[^""\\])*""))+[^()'""]*\)",
            RegexOptions.CultureInvariant);

        private static readonly Regex Whitespace = new Regex(@"\s+", RegexOptions.CultureInvariant);

        // Characters outside the attribute type token of the Mermaid entity relationship diagram lexer.
        private static readonly Regex UnsupportedCharacter = new Regex(
            @"[^A-Za-z0-9\-_\[\]\(\)\.,\*À-￿]",
            RegexOptions.CultureInvariant);

        /// <summary>
        /// Resolves the database column type of the specified property.
        /// </summary>
        /// <param name="property">The Entity Framework Core property mapped to the column.</param>
        /// <returns>
        /// The column type accepted by Mermaid, or <see langword="null"/> when the property has no relational type.
        /// </returns>
        public static string Resolve(IProperty property)
        {
            // The provider type mapping includes the facets (length, precision and scale) configured apart from the
            // column type; it is only relational on relational models, the configured column type being the fallback.
            var columnType = (property.FindTypeMapping() as RelationalTypeMapping)?.StoreType
                ?? property.FindAnnotation(RelationalAnnotationNames.ColumnType)?.Value as string;

            return Normalize(columnType);
        }

        /// <summary>
        /// Converts a database column type into a type accepted by Mermaid entity relationship diagrams.
        /// </summary>
        /// <param name="columnType">The database column type, such as <c>longtext CHARACTER SET utf8mb4</c>.</param>
        /// <returns>
        /// The column type without character set and collation clauses nor quoted value lists, with spaces replaced
        /// by underscores and without the characters Mermaid does not accept, or <see langword="null"/> when nothing
        /// is left of <paramref name="columnType"/>.
        /// </returns>
        public static string Normalize(string columnType)
        {
            if (string.IsNullOrWhiteSpace(columnType))
                return null;

            var type = CharacterSetOrCollationClause.Replace(columnType, string.Empty);
            type = QuotedValueList.Replace(type, string.Empty).Trim();
            type = Whitespace.Replace(type, SpaceReplacement);
            type = UnsupportedCharacter.Replace(type, string.Empty);

            return type.Length == 0 ? null : type;
        }
    }
}
#endif
