using Presentation.Context.DTOs.Notification;

namespace Presentation.Services.Interfaces;

/// <summary>
/// Interface dich vu thong bao. Cung cap cac phuong thuc gui notification realtime
/// den nguoi dung thong qua SignalR Hub va luu tru trong database.
/// </summary>
public interface INotificationService
{
    /// <summary>
    /// Gui notification den nguoi dung cu the.
    /// Flow: Lookup NotificationType by Code -> Luu Notification vao DB ->
    ///       Luu UserNotification (IsRead = false) -> Push qua SignalR Hub.
    /// </summary>
    /// <param name="request">Thong tin notification can gui.</param>
    /// <exception name="InvalidOperationException">NotificationType voi code cho truoc khong ton tai hoac inactive.</exception>
    Task PushNotificationAsync(PushNotificationRequest request);
}
