using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Presentation.Common.Constants;
using Presentation.Common.Extensions;

namespace Presentation.Context.Initialization;

public class RoleConfiguration : IEntityTypeConfiguration<IdentityRole>
{
    public const string AdminRoleId = "12e2cfc7-0105-4f40-af8f-d65fa9dd4c01";

    public void Configure(EntityTypeBuilder<IdentityRole> builder)
    {
        builder.HasData(
            new IdentityRole
            {
                Id = AdminRoleId,
                Name = SystemRole.Admin.ToRoleName(),
                NormalizedName = SystemRole.Admin.ToRoleName().ToUpperInvariant()
            },
            new IdentityRole
            {
                Id = "7a41c19b-c36b-4e6a-a28d-1926c0c21db3",
                Name = SystemRole.Maintainer.ToRoleName(),
                NormalizedName = SystemRole.Maintainer.ToRoleName().ToUpperInvariant()
            },
            new IdentityRole
            {
                Id = "55e2deae-4f70-4e8c-8f15-38b81db6a2a0",
                Name = SystemRole.Instructor.ToRoleName(),
                NormalizedName = SystemRole.Instructor.ToRoleName().ToUpperInvariant()
            },
            new IdentityRole
            {
                Id = "d7c8fc38-4e59-4d6d-b873-1df25f826359",
                Name = SystemRole.User.ToRoleName(),
                NormalizedName = SystemRole.User.ToRoleName().ToUpperInvariant()
            }
        );
    }
}
