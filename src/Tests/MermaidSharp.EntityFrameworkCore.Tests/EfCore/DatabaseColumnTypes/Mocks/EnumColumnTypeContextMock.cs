using Microsoft.EntityFrameworkCore;

namespace MermaidSharp.EntityFrameworkCore.Tests.EfCore.DatabaseColumnTypes.Mocks
{
    /// <summary>
    /// Maps products with MySQL value list column types, whose quoted values Mermaid does not accept.
    /// </summary>
    internal class EnumColumnTypeContextMock : DbContext
    {
        public EnumColumnTypeContextMock(DbContextOptions<EnumColumnTypeContextMock> options) : base(options)
        {
        }

        public DbSet<Product> Products => Set<Product>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasKey(p => p.Id);
                entity.Ignore(p => p.CreatedAt);
                entity.Ignore(p => p.Price);
                entity.Ignore(p => p.IsActive);
                entity.Property(p => p.Name).HasColumnType("enum('draft', 'published') CHARACTER SET utf8mb4");
            });
            base.OnModelCreating(modelBuilder);
        }
    }
}
