using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace Presentation.Services.Hubs;

/// <summary>
/// SignalR Hub trung tam cho gui notification realtime den client.
/// Client ket noi voi endpoint: /system-module/hubs/notification
/// Yeu cau JWT token hop le (dinh nghia boi [Authorize]).
/// </summary>
[Authorize]
public class NotificationHub : Hub
{
    /// <summary>
    /// Xu ly khi client ket noi thanh cong.
    /// </summary>
    public override async Task OnConnectedAsync()
    {
        await base.OnConnectedAsync();
    }

    /// <summary>
    /// Xu ly khi client ngat ket noi (bao gom ca mat ket noi co y).
    /// </summary>
    /// <param exception">Loai ngoai le neu co (null neu client ngat co y).</param>
    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        await base.OnDisconnectedAsync(exception);
    }
}
