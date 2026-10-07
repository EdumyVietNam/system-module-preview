using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Presentation.Common.Constants;
using Presentation.Context.CoreDBModelContext;
using Presentation.Models;
using Presentation.Services.Initialization;
using Xunit;

namespace Presentation.Services.Tests;

public sealed class IdentityBootstrapSeederTests
{
    [Fact]
    public async Task EmptyDatabase_CreatesRolesAndConfiguredAdmin_AndCanRunAgain()
    {
        using var provider = CreateProvider();
        using var scope = provider.CreateScope();
        var seeder = scope.ServiceProvider.GetRequiredService<IdentityBootstrapSeeder>();
        await seeder.EnsureIdentityDataAsync();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var admin = await db.Users.SingleAsync();
        var passwordHash = admin.PasswordHash;
        var manager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        Assert.Equal("bootstrap@example.com", admin.Email);
        Assert.True(admin.EmailConfirmed);
        Assert.True(await manager.CheckPasswordAsync(admin, "Bootstrap1!Test"));
        await seeder.EnsureIdentityDataAsync();
        Assert.Equal(4, await db.Roles.CountAsync());
        Assert.Equal(1, await db.Users.CountAsync());
        Assert.Equal(1, await db.UserRoles.CountAsync());
        Assert.Equal(passwordHash, admin.PasswordHash);
    }

    [Fact]
    public async Task MissingRoleAndMembership_AreRestored_WithoutChangingExistingAdmin()
    {
        using var provider = CreateProvider();
        using var scope = provider.CreateScope();
        var seeder = scope.ServiceProvider.GetRequiredService<IdentityBootstrapSeeder>();
        await seeder.EnsureIdentityDataAsync();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var admin = await db.Users.SingleAsync();
        admin.FullName = "Existing name";
        admin.Status = GeneralStatus.InActive;
        var passwordHash = admin.PasswordHash;
        db.UserRoles.RemoveRange(await db.UserRoles.ToListAsync());
        db.Roles.Remove(await db.Roles.SingleAsync(role => role.Name == "Instructor"));
        await db.SaveChangesAsync();
        provider.GetRequiredService<Microsoft.Extensions.Options.IOptions<BootstrapAdminOptions>>().Value.Password = "";
        await seeder.EnsureIdentityDataAsync();
        Assert.Equal(4, await db.Roles.CountAsync());
        Assert.Equal(1, await db.UserRoles.CountAsync());
        Assert.Equal("Existing name", admin.FullName);
        Assert.Equal(GeneralStatus.InActive, admin.Status);
        Assert.Equal(passwordHash, admin.PasswordHash);
    }

    [Theory]
    [InlineData("", "Bootstrap1!Test", "BootstrapAdmin:Email")]
    [InlineData("invalid", "Bootstrap1!Test", "BootstrapAdmin:Email")]
    [InlineData("bootstrap@example.com", "", "BootstrapAdmin:Password")]
    public async Task MissingRequiredConfiguration_FailsBeforeWriting(string email, string password, string error)
    {
        using var provider = CreateProvider(email, password);
        using var scope = provider.CreateScope();
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            scope.ServiceProvider.GetRequiredService<IdentityBootstrapSeeder>().EnsureIdentityDataAsync());
        Assert.Contains(error, exception.Message);
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        Assert.Empty(await db.Users.ToListAsync());
        Assert.Empty(await db.Roles.ToListAsync());
    }

    [Fact]
    public async Task InvalidPassword_FailsWithIdentityError_WithoutExposingPassword()
    {
        using var provider = CreateProvider(password: "weak");
        using var scope = provider.CreateScope();
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            scope.ServiceProvider.GetRequiredService<IdentityBootstrapSeeder>().EnsureIdentityDataAsync());
        Assert.Contains("Password", exception.Message);
        Assert.DoesNotContain("weak", exception.Message);
        Assert.Empty(await scope.ServiceProvider.GetRequiredService<ApplicationDbContext>().Users.ToListAsync());
    }

    private static ServiceProvider CreateProvider(
        string email = "bootstrap@example.com", string password = "Bootstrap1!Test")
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddDbContext<ApplicationDbContext>(options => options.UseInMemoryDatabase(Guid.NewGuid().ToString()));
        services.AddIdentityCore<ApplicationUser>(options => options.User.RequireUniqueEmail = true)
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<ApplicationDbContext>();
        services.Configure<BootstrapAdminOptions>(options =>
        {
            options.Email = email;
            options.Password = password;
        });
        services.AddScoped<IdentityBootstrapSeeder>();
        return services.BuildServiceProvider();
    }
}
