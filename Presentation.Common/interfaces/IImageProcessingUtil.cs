using Microsoft.AspNetCore.Http;

namespace Presentation.Common.Interfaces;

public interface IImageProcessingUtil
{
    /// <summary>
    /// Xử lý ảnh: Tự động xoay chuẩn EXIF, Resize giữ tỉ lệ và chuyển đổi sang WebP.
    /// </summary>
    Task<(byte[] FileData, string ContentType, string Extension)> ProcessToWebPAsync(
        IFormFile file,
        int maxSize = 1024,
        int quality = 80);

    /// <summary>
    /// Kiểm tra xem file upload có thực sự là ảnh hợp lệ hay không.
    /// </summary>
    bool IsImageFile(IFormFile file);
}