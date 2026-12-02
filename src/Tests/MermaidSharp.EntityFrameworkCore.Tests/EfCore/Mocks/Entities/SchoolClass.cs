namespace MermaidSharp.EntityFrameworkCore.Tests.EfCore.Mock.Entities
{
    internal class SchoolClass
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public int Level { get; set; }
        public int TeacherId { get; set; }
        public Teacher? Teacher { get; set; }
        public ICollection<Student> Students { get; set; } = [];
    }
}
