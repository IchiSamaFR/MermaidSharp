using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace MermaidSharp.EntityFrameworkCore.Tests.EfCore.DatabaseColumnTypes.Mocks
{
    /// <summary>
    /// Maps products with column types configured without facets, the length and precision being configured apart.
    /// </summary>
    internal class FacetedColumnTypeContextMock : DbContext
    {
        public FacetedColumnTypeContextMock(
            DbContextOptions<FacetedColumnTypeContextMock> options, string stringColumnType, string decimalColumnType)
            : base(options)
        {
            StringColumnType = stringColumnType;
            DecimalColumnType = decimalColumnType;
        }

        public string StringColumnType { get; }

        public string DecimalColumnType { get; }

        public DbSet<Product> Products => Set<Product>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.ReplaceService<IModelCacheKeyFactory, FacetedColumnTypeModelCacheKeyFactory>();
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasKey(p => p.Id);
                entity.Ignore(p => p.CreatedAt);
                entity.Ignore(p => p.IsActive);
                entity.Property(p => p.Name).HasColumnType(StringColumnType).HasMaxLength(50);
                entity.Property(p => p.Price).HasColumnType(DecimalColumnType).HasPrecision(10, 2);
            });
            base.OnModelCreating(modelBuilder);
        }
    }
}
