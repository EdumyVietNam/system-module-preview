using Presentation.Common.Constants;

namespace Presentation.Common.Extensions;

public static class SystemRoleExtensions
{
    public static string ToRoleName(this SystemRole role)
        => role.ToString();
}
