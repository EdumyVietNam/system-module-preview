using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace Presentation.Services.Hubs;

/// <summary>
/// Hub chỉ dùng để nhận sự kiện chat realtime. Mọi thao tác ghi được thực hiện qua REST API.
/// </summary>
[Authorize]
public class ChatHub : Hub
{
}
