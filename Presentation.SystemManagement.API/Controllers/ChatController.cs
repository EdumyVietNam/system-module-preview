using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Presentation.Context.DTOs.Chat;
using Presentation.Context.DTOs.Pagination;
using Presentation.Services.Interfaces;

namespace Presentation.SystemManagement.API.Controllers;

[ApiController]
[Route("[controller]")]
[Authorize]
public class ChatController : ControllerBase
{
    private readonly IChatService _chatService;
    private readonly ILogger<ChatController> _logger;
    private readonly IStringLocalizer _localizer;

    public ChatController(
        IChatService chatService,
        ILogger<ChatController> logger,
        IStringLocalizerFactory stringLocalizerFactory)
    {
        _chatService = chatService;
        _logger = logger;
        _localizer = stringLocalizerFactory.Create("ChatController", "Presentation.SystemManagement.API");
    }

    /// <summary>Tạo hoặc lấy phòng chat của học viên trong khóa học.</summary>
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] ChatConversationCreate request,
        CancellationToken cancellationToken)
        => await ExecuteAsync(() => _chatService.CreateOrGetAsync(
            CurrentUserId(), request.CourseId, cancellationToken));

    /// <summary>Lấy danh sách phòng chat của người dùng hiện tại.</summary>
    [HttpPost("[action]")]
    public async Task<IActionResult> Pagination(
        [FromBody] PagingRequest request,
        CancellationToken cancellationToken)
        => await ExecuteAsync(() => _chatService.GetPageAsync(
            CurrentUserId(), request.PageNumber, request.PageSize, request.Keyword, cancellationToken));

    /// <summary>Lấy chi tiết phòng chat nếu người dùng là thành viên.</summary>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        => await ExecuteAsync(() => _chatService.GetAsync(CurrentUserId(), id, cancellationToken));

    /// <summary>Lấy lịch sử tin nhắn theo cursor, trả về theo thứ tự cũ đến mới.</summary>
    [HttpGet("{id:int}/messages")]
    public async Task<IActionResult> GetMessages(
        int id,
        [FromQuery] long? beforeMessageId,
        [FromQuery] int pageSize = 30,
        [FromQuery] long? afterMessageId = null,
        CancellationToken cancellationToken = default)
        => await ExecuteAsync(() => _chatService.GetMessagesAsync(
            CurrentUserId(), id, beforeMessageId, pageSize, cancellationToken, afterMessageId));

    [HttpGet("unread-count")]
    public async Task<IActionResult> GetUnreadCount(CancellationToken cancellationToken)
        => await ExecuteAsync(() => _chatService.GetUnreadCountAsync(CurrentUserId(), cancellationToken));

    /// <summary>Gửi tin nhắn text. ClientMessageId giúp retry an toàn.</summary>
    [HttpPost("{id:int}/messages")]
    public async Task<IActionResult> SendMessage(
        int id,
        [FromBody] ChatMessageCreate request,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await _chatService.SendAsync(CurrentUserId(), id, request, cancellationToken);
            return result.Created
                ? CreatedAtAction(nameof(GetById), new { id }, result.Message)
                : Ok(result.Message);
        }
        catch (ChatServiceException exception)
        {
            return MapError(exception);
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Error sending chat message in conversation {ConversationId}", id);
            return StatusCode(500, _localizer["internal_server_error"].Value);
        }
    }

    /// <summary>Đánh dấu đã đọc các tin nhắn đến một mốc tin nhắn.</summary>
    [HttpPut("{id:int}/read")]
    public async Task<IActionResult> MarkRead(
        int id,
        [FromBody] ChatReadUpdate request,
        CancellationToken cancellationToken)
        => await ExecuteAsync(() => _chatService.MarkReadAsync(
            CurrentUserId(), id, request.UpToMessageId, cancellationToken));

    private string CurrentUserId()
        => User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new ChatServiceException(ChatError.UserInactive);

    private async Task<IActionResult> ExecuteAsync<T>(Func<Task<T>> action)
    {
        try
        {
            return Ok(await action());
        }
        catch (ChatServiceException exception)
        {
            return MapError(exception);
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Error processing chat request");
            return StatusCode(500, _localizer["internal_server_error"].Value);
        }
    }

    private IActionResult MapError(ChatServiceException exception)
        => exception.Error switch
        {
            ChatError.CourseNotFound => NotFound(_localizer["course_not_found"].Value),
            ChatError.ConversationNotFound => NotFound(_localizer["conversation_not_found"].Value),
            ChatError.MessageNotFound => NotFound(_localizer["message_not_found"].Value),
            ChatError.UserInactive => StatusCode(403, _localizer["user_inactive"].Value),
            ChatError.EnrollmentRequired => StatusCode(403, _localizer["enrollment_required"].Value),
            ChatError.SendDisabled => StatusCode(403, new { code = "chat_send_disabled", message = _localizer["send_disabled"].Value }),
            ChatError.DuplicateClientMessage => Conflict(_localizer["duplicate_client_message"].Value),
            ChatError.InvalidParticipant => BadRequest(_localizer["invalid_participant"].Value),
            _ => BadRequest(_localizer["invalid_request"].Value)
        };
}
