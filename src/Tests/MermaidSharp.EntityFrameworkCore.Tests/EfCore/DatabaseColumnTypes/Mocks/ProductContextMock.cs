using Microsoft.EntityFrameworkCore;

namespace MermaidSharp.EntityFrameworkCore.Tests.EfCore.DatabaseColumnTypes.Mocks
{
    /// <summary>
    /// Maps products with the default type mapping of the database provider.
    /// </summary>
    internal class ProductContextMock : DbContext
    {
        public ProductContextMock(DbContextOptions<ProductContextMock> options) : base(options)
        {
        }

        public DbSet<Product> Products => Set<Product>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasKey(p => p.Id);
                entity.Property(p => p.Name).HasMaxLength(50);
                entity.Property(p => p.Price).HasPrecision(10, 2);
            });
            base.OnModelCreating(modelBuilder);
        }
    }
}
