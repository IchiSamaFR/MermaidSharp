using MermaidSharp.EntityFrameworkCore.Contexts;
using MermaidSharp.Enums;

namespace MermaidSharp.EntityFrameworkCore.Models
{
    internal class DiagramColumn
    {
        public PropertyTypeContext Property { get; set; }
        public string Name { get; set; }
        public string TypeName { get; set; }
        public bool IsNullable { get; set; }
        public RelationConstraintType ColumnKeyType { get; set; }
    }
}
