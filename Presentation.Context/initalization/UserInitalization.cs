using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Presentation.Common.Constants;
using Presentation.Models;

namespace Presentation.Context.Initialization;

public class UserConfiguration : IEntityTypeConfiguration<ApplicationUser>
{
    public const string AdminUserId = "a1b2c3d4-e5f6-7890-abcd-ef1234567890";
    private const string AdminPasswordHash = "AQAAAAIAAYagAAAAEIjMibZN/E8iSVJefARj2DVVDRCjausJUP1FO7MIKGFaOa1/8KDH2HJ+50pevEQgUQ==";

    public void Configure(EntityTypeBuilder<ApplicationUser> builder)
    {
        builder.HasData(
            new ApplicationUser
            {
                Id = AdminUserId,
                UserName = "admin@edumy.com",
                NormalizedUserName = "ADMIN@EDUMY.COM",
                Email = "admin@edumy.com",
                NormalizedEmail = "ADMIN@EDUMY.COM",
                EmailConfirmed = true,
                PhoneNumberConfirmed = false,
                TwoFactorEnabled = false,
                LockoutEnabled = false,
                FullName = "System Admin",
                PasswordHash = AdminPasswordHash,
                SecurityStamp = "fixed-security-stamp-seed-admin",
                ConcurrencyStamp = "1",
                AccessFailedCount = 0,
                Status = GeneralStatus.Active,
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            }
        );
    }
}

public class UserRoleConfiguration : IEntityTypeConfiguration<IdentityUserRole<string>>
{
    public void Configure(EntityTypeBuilder<IdentityUserRole<string>> builder)
    {
        builder.HasData(
            new IdentityUserRole<string>
            {
                UserId = UserConfiguration.AdminUserId,
                RoleId = RoleConfiguration.AdminRoleId
            }
        );
    }
}
