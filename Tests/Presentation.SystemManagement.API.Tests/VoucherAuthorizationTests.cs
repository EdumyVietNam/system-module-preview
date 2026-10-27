using System.Data.Common;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Presentation.Common.Constants;
using Presentation.Configurations;
using Presentation.Context.CoreDBModelContext;
using Presentation.Context.ViewModels;
using Presentation.Extensions;
using Presentation.Extensions.AutoMapper;
using Presentation.Models;
using Presentation.Repository.Repositories;
using Presentation.Services.Interfaces;
using Presentation.Services.Services;
using Presentation.SystemManagement.API.Controllers;
using Xunit;

namespace Presentation.SystemManagement.API.Tests;

public sealed class VoucherAuthorizationTests
{
    private const string Path = "/system-module/api/v2/Voucher";

    [Theory]
    [InlineData("/1")]
    [InlineData("/voucher-available")]
    public async Task Anonymous_IsChallengedBeforeReadingVouchers(string suffix)
    {
        await using var test = await Fixture.Create();
        using var response = await test.Client.GetAsync(Path + suffix);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal("Bearer", Assert.Single(response.Headers.WwwAuthenticate).Scheme);
        Assert.Empty(test.Commands.Sql);
    }

    [Fact]
    public async Task AvailableOwner_ReceivesUnchangedVoucherVmAndGrantEnvelope()
    {
        await using var test = await Fixture.Create();
        test.Authenticate("owner");

        using var detail = await test.Get("/1", HttpStatusCode.OK);
        using var available = await test.Get("/voucher-available", HttpStatusCode.OK);
        var item = available.RootElement.GetProperty("data").EnumerateArray()
            .Single(x => x.GetProperty("voucherId").GetInt32() == 1);
        var voucher = detail.RootElement.GetProperty("data");

        Assert.True(detail.RootElement.GetProperty("success").GetBoolean());
        Assert.Equal("", detail.RootElement.GetProperty("error").GetString());
        Assert.Equal(item.GetProperty("voucher").GetRawText(), voucher.GetRawText());
        Assert.Equal("owner", item.GetProperty("userId").GetString());
        Assert.Equal(1, voucher.GetProperty("id").GetInt32());
        Assert.Equal("VOUCHER-1", voucher.GetProperty("code").GetString());
        Assert.Equal(20, voucher.GetProperty("discountValue").GetDecimal());
        Assert.Equal(JsonValueKind.Null, voucher.GetProperty("description").ValueKind);
        Assert.Equal(JsonValueKind.Null, voucher.GetProperty("maxDiscountAmount").ValueKind);
        Assert.Equal(typeof(VoucherVM).GetProperties().Length, voucher.EnumerateObject().Count());
        Assert.Equal(typeof(VoucherAvailableVM).GetProperties().Length, item.EnumerateObject().Count());
    }

    [Theory]
    [InlineData(1, "other")]
    [InlineData(2, "owner")]
    [InlineData(3, "owner")]
    [InlineData(4, "owner")]
    [InlineData(5, "owner")]
    [InlineData(6, "owner")]
    [InlineData(7, "owner")]
    [InlineData(8, "owner")]
    [InlineData(9, "owner")]
    [InlineData(10, "owner")]
    [InlineData(11, "owner")]
    [InlineData(16, "owner")]
    [InlineData(999, "owner")]
    public async Task UnavailableOrUnownedVoucher_HasSame404AsMissing(int id, string userId)
    {
        await using var test = await Fixture.Create();
        test.Authenticate(userId);
        using var denied = await test.Get($"/{id}?userId=owner", HttpStatusCode.NotFound);
        using var missing = await test.Get("/999", HttpStatusCode.NotFound);

        Assert.Equal(missing.RootElement.GetRawText(), denied.RootElement.GetRawText());
        Assert.False(denied.RootElement.GetProperty("success").GetBoolean());
        using var available = await test.Get("/voucher-available", HttpStatusCode.OK);
        Assert.DoesNotContain(available.RootElement.GetProperty("data").EnumerateArray(),
            item => item.GetProperty("voucherId").GetInt32() == id);
    }

    [Theory]
    [InlineData(12)] // An expired reservation no longer blocks the owner.
    [InlineData(13)] // A released reservation does not block the owner.
    [InlineData(14)] // Another user's reservation must not block this owner.
    [InlineData(15)] // Null start/end/grant expiry means no time limit.
    public async Task NonBlockingReservationOrUnboundedValidity_RemainsAvailable(int id)
    {
        await using var test = await Fixture.Create();
        test.Authenticate("owner");
        using var detail = await test.Get($"/{id}", HttpStatusCode.OK);
        using var available = await test.Get("/voucher-available", HttpStatusCode.OK);

        Assert.Contains(available.RootElement.GetProperty("data").EnumerateArray(),
            item => item.GetProperty("voucherId").GetInt32() == id);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task AuthenticatedWithoutValidNameIdentifier_Gets404(string? userId)
    {
        await using var test = await Fixture.Create();
        test.Authenticate(userId);
        using var response = await test.Get("/1", HttpStatusCode.NotFound);

        Assert.Empty(test.Commands.Sql);
    }

    [Theory]
    [InlineData("Admin")]
    [InlineData("Maintainer")]
    public async Task ManagementRoles_KeepNonDeletedVisibilityWithoutGrants(string role)
    {
        await using var test = await Fixture.Create();
        // The management contract requires a role, not a voucher grant or user ID claim.
        test.Authenticate(null, role);
        foreach (var id in Enumerable.Range(1, 16).Where(id => id != 7))
        {
            using var detail = await test.Get($"/{id}", HttpStatusCode.OK);
            Assert.Equal(id, detail.RootElement.GetProperty("data").GetProperty("id").GetInt32());
        }

        using var deleted = await test.Get("/7", HttpStatusCode.NotFound);
        using var missing = await test.Get("/999", HttpStatusCode.NotFound);
        Assert.Equal(missing.RootElement.GetRawText(), deleted.RootElement.GetRawText());
    }

    [Fact]
    public async Task AvailableAndDetail_UseOneSqlReadEachRegardlessOfListSize()
    {
        await using var test = await Fixture.Create();
        await test.AddMoreVouchers(40);
        test.Authenticate("owner");
        using var available = await test.Get("/voucher-available", HttpStatusCode.OK);
        Assert.Equal(45, available.RootElement.GetProperty("data").GetArrayLength());
        var listSql = Assert.Single(test.Commands.Sql);
        Assert.Contains("EXISTS", listSql);
        Assert.Contains("VoucherUsages", listSql);

        test.Commands.Sql.Clear();
        using var detail = await test.Get("/1", HttpStatusCode.OK);
        Assert.Single(test.Commands.Sql);
    }

    [Fact]
    public async Task Available_OnlyReturnsOwnersEligibleGrantsAndPreservesEmptyArray()
    {
        await using var test = await Fixture.Create();
        test.Authenticate("owner");
        using var owner = await test.Get("/voucher-available", HttpStatusCode.OK);
        Assert.Equal(new[] { 1, 12, 13, 14, 15 }, owner.RootElement.GetProperty("data").EnumerateArray()
            .Select(item => item.GetProperty("voucherId").GetInt32()).OrderBy(id => id));

        test.Authenticate("no-grants");
        using var empty = await test.Get("/voucher-available", HttpStatusCode.OK);
        Assert.Equal("[]", empty.RootElement.GetProperty("data").GetRawText());
    }

    [Theory]
    [InlineData("Admin")]
    [InlineData("Maintainer")]
    public async Task ManagementRoles_DoNotWidenAvailableList(string role)
    {
        await using var test = await Fixture.Create();
        test.Authenticate("owner", role);
        using var available = await test.Get("/voucher-available", HttpStatusCode.OK);
        Assert.Equal(new[] { 1, 12, 13, 14, 15 }, available.RootElement.GetProperty("data").EnumerateArray()
            .Select(item => item.GetProperty("voucherId").GetInt32()).OrderBy(id => id));
    }

    [Fact]
    public async Task OtherVoucherActions_StillRequireManagementPolicy()
    {
        await using var test = await Fixture.Create();
        test.Authenticate("owner");
        using var denied = await test.Client.GetAsync(Path);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Empty(test.Commands.Sql);

        test.Authenticate("admin", "Admin");
        using var allowed = await test.Get("", HttpStatusCode.OK);
        Assert.Equal(JsonValueKind.Array, allowed.RootElement.GetProperty("data").ValueKind);
        foreach (var name in new[] { "GetActive", "Pagination", "Create", "Update", "Delete", "Revoke" })
        {
            var action = typeof(VoucherController).GetMethod(name)!;
            var authorization = Assert.Single(action.GetCustomAttributes(typeof(AuthorizeAttribute), true)
                .Cast<AuthorizeAttribute>());
            Assert.Equal(AuthorizePolicies.AdminOrMaintainer, authorization.Policy);
        }
    }

    private sealed class Commands : DbCommandInterceptor
    {
        public List<string> Sql { get; } = [];

        public override InterceptionResult<DbDataReader> ReaderExecuting(DbCommand command,
            CommandEventData eventData, InterceptionResult<DbDataReader> result)
        {
            Sql.Add(command.CommandText);
            return result;
        }
    }

    private sealed class Fixture(SqliteConnection connection, TestServer server, SymmetricSecurityKey key,
        Commands commands) : IAsyncDisposable
    {
        public HttpClient Client { get; } = server.CreateClient();
        public Commands Commands { get; } = commands;

        public static async Task<Fixture> Create()
        {
            // No production Program, appsettings, bootstrap seeder, or external database is loaded.
            var connection = new SqliteConnection("Data Source=:memory:");
            await connection.OpenAsync();
            var key = new SymmetricSecurityKey(RandomNumberGenerator.GetBytes(32));
            var commands = new Commands();
            var server = new TestServer(new WebHostBuilder()
                .ConfigureServices(services =>
                {
                    services.AddLogging();
                    services.AddLocalization(options => options.ResourcesPath = "Resources");
                    services.AddDbContext<ApplicationDbContext>(options =>
                        options.UseSqlite(connection).AddInterceptors(commands));
                    services.AddScoped<IVoucherService, VoucherService>();
                    services.AddScoped<Presentation.Repository.Interfaces.IVoucherRepository, VoucherRepository>();
                    services.AddScoped<IUserVoucherService, UserVoucherService>();
                    services.AddScoped<Presentation.Repository.Interfaces.IUserVoucherRepository, UserVoucherRepository>();
                    services.AddScoped<IVoucherUsageService, VoucherUsageService>();
                    services.AddScoped<Presentation.Repository.Interfaces.IVoucherUsageRepository, VoucherUsageRepository>();
                    services.AddScoped<ICatVoucherTypeService, CatVoucherTypeService>();
                    services.AddScoped<Presentation.Repository.Interfaces.IVoucherTypeRepository, VoucherTypeRepository>();
                    services.AddAutoMapper(config => config.AddProfile<AutoMapperConfiguration>());
                    services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
                    {
                        options.TokenValidationParameters = new TokenValidationParameters
                        {
                            ValidateIssuer = true,
                            ValidateAudience = true,
                            ValidateLifetime = true,
                            ValidateIssuerSigningKey = true,
                            ValidIssuer = "voucher-tests",
                            ValidAudience = "voucher-tests",
                            IssuerSigningKey = key,
                            RoleClaimType = ClaimTypes.Role,
                            NameClaimType = ClaimTypes.NameIdentifier
                        };
                    });
                    services.AddAuthorization(options =>
                    {
                        options.FallbackPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build();
                        options.AddPolicy(AuthorizePolicies.AdminOrMaintainer,
                            policy => policy.RequireRole("Admin", "Maintainer"));
                    });
                    services.AddControllers(options =>
                    {
                        options.Filters.Add(typeof(ReturnResponseAttribute));
                        options.Filters.Add(new AuthorizeFilter());
                        options.Conventions.Insert(0,
                            new RoutingConfiguration(new RouteAttribute("system-module/api/v2")));
                    }).AddApplicationPart(typeof(VoucherController).Assembly);
                })
                .Configure(app =>
                {
                    app.UseRouting();
                    app.UseAuthentication();
                    app.UseAuthorization();
                    app.UseEndpoints(endpoints => endpoints.MapControllers());
                }));
            var fixture = new Fixture(connection, server, key, commands);
            try
            {
                using var scope = server.Services.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                await db.Database.EnsureCreatedAsync();
                db.Users.AddRange(new ApplicationUser { Id = "owner", FullName = "Owner" },
                    new ApplicationUser { Id = "other", FullName = "Other" });
                db.CAT_VoucherTypes.Add(new CAT_VoucherType { Id = 1, Code = "TEST" });
                var now = DateTime.UtcNow;
                for (var id = 1; id <= 16; id++)
                {
                    var voucher = NewVoucher(id);
                    if (id == 6) voucher.Status = GeneralStatus.InActive;
                    if (id == 7) voucher.Status = GeneralStatus.Deleted;
                    if (id == 8) voucher.EndDate = now.AddDays(-1);
                    if (id == 9) voucher.StartDate = now.AddDays(1);
                    if (id == 15) { voucher.StartDate = null; voucher.EndDate = null; }
                    db.Vouchers.Add(voucher);
                    if (id == 2) continue; // Existing voucher without any grant.
                    var grant = new UserVoucher
                    {
                        UserId = id == 16 ? "other" : "owner", VoucherId = id,
                        ExpireAt = id == 15 ? null : now.AddDays(1)
                    };
                    if (id == 3) grant.IsUsed = true;
                    if (id == 4) grant.RevokedAt = now.AddDays(-1);
                    if (id == 5) grant.ExpireAt = now.AddDays(-1);
                    db.UserVouchers.Add(grant);
                }

                for (var id = 10; id <= 14; id++)
                {
                    var userId = id == 14 ? "other" : "owner";
                    if (id == 14) db.UserVouchers.Add(new UserVoucher { UserId = userId, VoucherId = id });
                    db.PaymentOrders.Add(new PaymentOrder { Id = id, Code = $"ORDER-{id}", UserId = userId });
                    db.VoucherUsages.Add(new VoucherUsage
                    {
                        UserId = userId, VoucherId = id, PaymentOrderId = id,
                        Status = id == 13 ? VoucherUsageStatus.Released : VoucherUsageStatus.Reserved,
                        ReservedUntil = id == 11 ? null : id == 12 ? now.AddDays(-1) : now.AddDays(1)
                    });
                }

                await db.SaveChangesAsync();
                commands.Sql.Clear();
                return fixture;
            }
            catch
            {
                await fixture.DisposeAsync();
                throw;
            }
        }

        public void Authenticate(string? userId, string role = "User")
        {
            var claims = new List<Claim> { new(ClaimTypes.Role, role) };
            if (userId is not null) claims.Add(new Claim(ClaimTypes.NameIdentifier, userId));
            var token = new JwtSecurityToken("voucher-tests", "voucher-tests", claims,
                expires: DateTime.UtcNow.AddMinutes(5),
                signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));
            Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer",
                new JwtSecurityTokenHandler().WriteToken(token));
        }

        public async Task<JsonDocument> Get(string suffix, HttpStatusCode expected)
        {
            using var response = await Client.GetAsync(Path + suffix);
            Assert.Equal(expected, response.StatusCode);
            return JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        }

        public async Task AddMoreVouchers(int count)
        {
            using var scope = server.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            foreach (var id in Enumerable.Range(100, count))
            {
                db.Vouchers.Add(NewVoucher(id));
                db.UserVouchers.Add(new UserVoucher { UserId = "owner", VoucherId = id });
            }

            await db.SaveChangesAsync();
            Commands.Sql.Clear();
        }

        private static Voucher NewVoucher(int id) => new()
        {
            Id = id, Code = $"VOUCHER-{id}", Name = $"Voucher {id}", VoucherTypeId = 1,
            Status = GeneralStatus.Active, DiscountType = 0, DiscountValue = 20,
            MinOrderAmount = 100, CreatedAt = DateTime.UtcNow,
            StartDate = DateTime.UtcNow.AddDays(-1), EndDate = DateTime.UtcNow.AddDays(1)
        };

        public async ValueTask DisposeAsync()
        {
            Client.Dispose();
            server.Dispose();
            await connection.DisposeAsync();
        }
    }
}
