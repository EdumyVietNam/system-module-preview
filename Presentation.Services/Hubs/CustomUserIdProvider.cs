using System.Security.Claims;
using Microsoft.AspNetCore.SignalR;

namespace Presentation.Services.Hubs;

/// <summary>
/// Custom UserIdProvider cho SignalR.
/// Maps JWT claim sang User ID de SignalR co the push notification dung user.
/// Dang ky tu dong boi Autofac qua assembly scanning.
/// </summary>
public class CustomUserIdProvider : IUserIdProvider
{
    /// <summary>
    /// Lay User ID tu JWT claims cua Hub connection.
    /// Uu tien ClaimTypes.NameIdentifier, fallback "sub".
    /// </summary>
    /// <param name="connection">Hub connection context chua JWT claims.</param>
    /// <returns>User ID string hoac null neu khong tim thay claim.</returns>
    public string? GetUserId(HubConnectionContext connection)
    {
        return connection.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value
            ?? connection.User?.FindFirst("sub")?.Value;
    }
}
