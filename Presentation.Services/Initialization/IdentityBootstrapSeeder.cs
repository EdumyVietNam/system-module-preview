using System.ComponentModel.DataAnnotations;
using System.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Presentation.Common.Constants;
using Presentation.Common.Extensions;
using Presentation.Context.CoreDBModelContext;
using Presentation.Context.Initialization;
using Presentation.Models;

namespace Presentation.Services.Initialization;

public sealed class IdentityBootstrapSeeder(
    ApplicationDbContext db,
    RoleManager<IdentityRole> roleManager,
    UserManager<ApplicationUser> userManager,
    IOptions<BootstrapAdminOptions> options,
    ILogger<IdentityBootstrapSeeder> logger)
{
    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        // All instances use the same transaction-scoped lock before checking data.
        await using var transaction = await db.Database.BeginTransactionAsync(
            IsolationLevel.ReadCommitted, cancellationToken);
        await db.Database.ExecuteSqlRawAsync(
            "SELECT pg_advisory_xact_lock(74201936051701)", cancellationToken);
        await EnsureIdentityDataAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        logger.LogInformation("Startup role/admin initialization completed.");
    }

    internal async Task EnsureIdentityDataAsync(CancellationToken cancellationToken = default)
    {
        var email = (options.Value.Email ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(email) || !new EmailAddressAttribute().IsValid(email))
            throw new InvalidOperationException("BootstrapAdmin:Email must be a valid email address.");

        var admin = await userManager.FindByEmailAsync(email);
        if (admin is null && string.IsNullOrWhiteSpace(options.Value.Password))
            throw new InvalidOperationException(
                "BootstrapAdmin:Password is required when the configured admin does not exist.");

        (SystemRole Role, string Id)[] roles =
        [
            (SystemRole.Admin, RoleConfiguration.AdminRoleId),
            (SystemRole.Maintainer, "7a41c19b-c36b-4e6a-a28d-1926c0c21db3"),
            (SystemRole.Instructor, "55e2deae-4f70-4e8c-8f15-38b81db6a2a0"),
            (SystemRole.User, "d7c8fc38-4e59-4d6d-b873-1df25f826359")
        ];

        foreach (var (role, id) in roles)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var name = role.ToRoleName();
            if (!await roleManager.RoleExistsAsync(name))
            {
                RequireSuccess(await roleManager.CreateAsync(new IdentityRole(name) { Id = id }),
                    "create system role");
                logger.LogInformation("Created missing system role {Role}.", name);
            }
        }

        if (admin is null)
        {
            admin = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                FullName = "System Admin",
                Status = GeneralStatus.Active
            };
            RequireSuccess(await userManager.CreateAsync(admin, options.Value.Password), "create bootstrap admin");
            logger.LogInformation("Created configured bootstrap admin.");
        }

        var adminRole = SystemRole.Admin.ToRoleName();
        if (!await userManager.IsInRoleAsync(admin, adminRole))
        {
            RequireSuccess(await userManager.AddToRoleAsync(admin, adminRole), "assign admin role");
            logger.LogInformation("Assigned missing Admin role to configured bootstrap admin.");
        }
    }

    private static void RequireSuccess(IdentityResult result, string operation)
    {
        if (!result.Succeeded)
            // Error codes give diagnostics without exposing custom validator descriptions/secrets.
            throw new InvalidOperationException(
                $"Unable to {operation}: {string.Join(", ", result.Errors.Select(error => error.Code))}");
    }
}
