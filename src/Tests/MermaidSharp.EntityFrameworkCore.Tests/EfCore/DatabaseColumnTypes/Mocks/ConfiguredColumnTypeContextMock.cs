using Microsoft.EntityFrameworkCore;

namespace MermaidSharp.EntityFrameworkCore.Tests.EfCore.DatabaseColumnTypes.Mocks
{
    /// <summary>
    /// Maps products with column types configured explicitly, including spaces and character set clauses.
    /// </summary>
    internal class ConfiguredColumnTypeContextMock : DbContext
    {
        public ConfiguredColumnTypeContextMock(DbContextOptions<ConfiguredColumnTypeContextMock> options)
            : base(options)
        {
        }

        public DbSet<Product> Products => Set<Product>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasKey(p => p.Id);
                entity.Property(p => p.Id).HasColumnType("int unsigned");
                entity.Property(p => p.Name).HasColumnType("varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_bin");
                entity.Property(p => p.Price).HasColumnType("decimal(10,2)");
                entity.Property(p => p.CreatedAt).HasColumnType("timestamp  with   time zone");
                entity.Property(p => p.IsActive).HasColumnType("tinyint(1)");
            });
            base.OnModelCreating(modelBuilder);
        }
    }
}
