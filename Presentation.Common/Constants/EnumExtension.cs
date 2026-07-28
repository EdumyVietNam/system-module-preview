using Presentation.Common.Constants;

namespace Presentation.Common.Extensions;

public static class SystemRoleExtensions
{
    public static string ToRoleName(this SystemRole role)
        => role.ToString();
}

public static class JobTypeExtensions
{
    public static string ToJobTypeName(this JobType type)
        => type.ToString();
}
