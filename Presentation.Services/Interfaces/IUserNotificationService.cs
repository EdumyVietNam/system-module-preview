using Presentation.Context.DTOs.Notification;
using Presentation.Context.DTOs.Pagination;
using Presentation.Context.ViewModels;

namespace Presentation.Services.Interfaces;

/// <summary>
/// Service quản lý thông báo của người dùng đang đăng nhập.
/// </summary>
public interface IUserNotificationService
{
    /// <summary>Đếm thông báo chưa đọc của người dùng.</summary>
    /// <param name="userId">ID người dùng.</param>
    /// <returns>Số thông báo chưa đọc.</returns>
    Task<int> GetUnreadCountAsync(string userId);
    /// <summary>
    /// Lấy danh sách thông báo của một người dùng, sắp xếp theo ngày tạo giảm dần.
    /// </summary>
    /// <param name="userId">ID người dùng.</param>
    /// <param name="request">Thông tin phân trang.</param>
    /// <returns>Danh sách thông báo đã phân trang.</returns>
    Task<PagingResponse<UserNotificationVM>> GetMyNotificationsAsync(string userId, PagingRequest request);

    /// <summary>
    /// Lấy chi tiết một thông báo của người dùng.
    /// </summary>
    /// <param name="userId">ID người dùng.</param>
    /// <param name="notificationId">ID thông báo.</param>
    /// <returns>Thông tin thông báo, hoặc null nếu không tìm thấy.</returns>
    Task<UserNotificationVM?> GetByIdAsync(string userId, int notificationId);

    /// <summary>
    /// Đánh dấu danh sách thông báo là đã đọc.
    /// </summary>
    /// <param name="userId">ID người dùng.</param>
    /// <param name="request">Danh sách ID thông báo cần đánh dấu.</param>
    /// <returns>true nếu thành công.</returns>
    Task<bool> MarkAsReadAsync(string userId, MarkAsReadRequest request);

    /// <summary>Đánh dấu toàn bộ thông báo chưa đọc của một người dùng là đã đọc.</summary>
    /// <param name="userId">ID người dùng.</param>
    /// <returns>Số thông báo được cập nhật.</returns>
    Task<int> MarkAllAsReadAsync(string userId);
}
