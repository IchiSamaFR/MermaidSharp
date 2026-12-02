using Microsoft.EntityFrameworkCore;

namespace MermaidSharp.EntityFrameworkCore.Tests.EfCore.DatabaseColumnTypes
{
    /// <summary>
    /// Builds context options for each database provider supported by the tests.
    /// </summary>
    /// <remarks>
    /// The models are built by the real providers without opening a connection, so no database is needed.
    /// </remarks>
    internal static class DatabaseProvider
    {
        public const string MySql = nameof(MySql);
        public const string Oracle = nameof(Oracle);
        public const string PostgreSql = nameof(PostgreSql);
        public const string Sqlite = nameof(Sqlite);
        public const string SqlServer = nameof(SqlServer);

        public static DbContextOptions<TContext> CreateOptions<TContext>(string provider)
            where TContext : DbContext
        {
            var builder = new DbContextOptionsBuilder<TContext>();
            switch (provider)
            {
                case MySql:
                    builder.UseMySQL("server=localhost;database=mermaid");
                    break;
                case Oracle:
                    builder.UseOracle("User Id=mermaid;Password=mermaid;Data Source=localhost/mermaid");
                    break;
                case PostgreSql:
                    builder.UseNpgsql("Host=localhost;Database=mermaid");
                    break;
                case Sqlite:
                    builder.UseSqlite("Data Source=:memory:");
                    break;
                case SqlServer:
                    builder.UseSqlServer("Server=localhost;Database=mermaid");
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(provider), provider, "Unknown database provider.");
            }

            return builder.Options;
        }
    }
}
