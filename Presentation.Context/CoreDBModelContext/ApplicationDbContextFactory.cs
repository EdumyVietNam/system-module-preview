using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using Pgvector.EntityFrameworkCore;

namespace Presentation.Context.CoreDBModelContext;

/// <summary>Creates the context from the API appsettings.json without starting seeders or jobs.</summary>
public sealed class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    public ApplicationDbContext CreateDbContext(string[] args)
    {
        var workingDirectory = Directory.GetCurrentDirectory();
        var apiDirectory = File.Exists(Path.Combine(workingDirectory, "Presentation.SystemManagement.API.csproj"))
            ? workingDirectory
            : Path.Combine(workingDirectory, "Presentation.SystemManagement.API");

        if (!File.Exists(Path.Combine(apiDirectory, "appsettings.json")))
        {
            throw new InvalidOperationException(
                "Cannot find Presentation.SystemManagement.API/appsettings.json. " +
                "Run EF commands from SystemManagementModule or Presentation.SystemManagement.API.");
        }

        var configuration = new ConfigurationBuilder()
            .SetBasePath(apiDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
            .Build();
        var connection = configuration.GetConnectionString("DbConnection");
        if (string.IsNullOrWhiteSpace(connection))
        {
            throw new InvalidOperationException(
                "ConnectionStrings:DbConnection is missing or empty in " +
                "Presentation.SystemManagement.API/appsettings.json.");
        }

        return new ApplicationDbContext(new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseNpgsql(connection, postgres => postgres.UseVector()).Options);
    }
}
