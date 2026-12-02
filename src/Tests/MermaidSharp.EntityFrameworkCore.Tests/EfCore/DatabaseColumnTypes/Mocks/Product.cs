namespace MermaidSharp.EntityFrameworkCore.Tests.EfCore.DatabaseColumnTypes.Mocks
{
    internal class Product
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public decimal Price { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsActive { get; set; }
    }
}
