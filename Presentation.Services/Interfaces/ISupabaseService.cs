using Microsoft.AspNetCore.Http;

namespace Presentation.Services.Interfaces;

public interface ISupabaseService
{
    /// <summary>
    /// Upload file trực tiếp từ form (chưa qua xử lý).
    /// </summary>
    Task<string> UploadFileAsync(IFormFile file, string folderPath = "", CancellationToken cancellationToken = default);

    /// <summary>
    /// Upload file từ mảng byte (thường dùng sau khi ảnh đã được xử lý/nén qua ImageSharp).
    /// </summary>
    Task<string> UploadProcessedFileAsync(byte[] fileBytes, string contentType, string extension, string folderPath = "", CancellationToken cancellationToken = default);

    /// <summary>
    /// Xóa một file trên Supabase Storage.
    /// </summary>
    Task<bool> DeleteFileAsync(string filePath, CancellationToken cancellationToken = default);

    /// <summary>
    /// Thay thế file cũ bằng file mới, giúp dọn dẹp storage.
    /// </summary>
    Task<string> ReplaceFileAsync(IFormFile newFile, string oldFilePath, string folderPath = "", CancellationToken cancellationToken = default);

    /// <summary>
    /// Lấy URL Public (Dành cho Public Bucket).
    /// </summary>
    string GetPublicUrl(string filePath);

    /// <summary>
    /// Tạo URL tạm thời (Signed URL) có thời hạn (Dành cho Private Bucket).
    /// </summary>
    Task<string> CreateSignedUrlAsync(string filePath, int expiresInSeconds = 3600, CancellationToken cancellationToken = default);
}