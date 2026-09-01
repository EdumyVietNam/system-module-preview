using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Presentation.Common.Constants;
using Presentation.Models;

namespace Presentation.Context.Initialization;

public class UserConfiguration : IEntityTypeConfiguration<ApplicationUser>
{
    public void Configure(EntityTypeBuilder<ApplicationUser> builder)
    {
        var passwordHash = new PasswordHasher<ApplicationUser>()
            .HashPassword(null, "Admin@123456");

        builder.HasData(
            new ApplicationUser
            {
                Id = "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
                UserName = "admin@edumy.com",
                NormalizedUserName = "ADMIN@EDUMY.COM",
                Email = "admin@edumy.com",
                NormalizedEmail = "ADMIN@EDUMY.COM",
                EmailConfirmed = true,
                PhoneNumberConfirmed = false,
                TwoFactorEnabled = false,
                LockoutEnabled = false,
                FullName = "System Admin",
                PasswordHash = passwordHash,
                SecurityStamp = "fixed-security-stamp-seed-admin",
                ConcurrencyStamp = "1",
                AccessFailedCount = 0,
                Status = GeneralStatus.Active,
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            }
        );
    }
}
