using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Pgvector.EntityFrameworkCore;

namespace Presentation.Context.CoreDBModelContext;

/// <summary>Scaffolds without starting the API, seeders or background jobs.</summary>
public sealed class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    public ApplicationDbContext CreateDbContext(string[] args)
    {
        // Scaffolding does not connect. Applying migrations requires an explicit target.
        var connection = Environment.GetEnvironmentVariable("EDUMY_MIGRATIONS_CONNECTION_STRING")
            ?? "Host=127.0.0.1;Port=1;Database=migration_scaffold_only;Username=unused;Timeout=1";
        return new ApplicationDbContext(new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseNpgsql(connection, postgres => postgres.UseVector()).Options);
    }
}
