using Microsoft.AspNetCore.Http;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Webp;
using SixLabors.ImageSharp.Processing;
using Presentation.Common.Interfaces;

namespace Presentation.Common.Utilities;

public class ImageProcessingUtil : IImageProcessingUtil
{
    // Các định dạng MIME type hợp lệ được phép upload
    private readonly string[] _permittedMimeTypes = { "image/jpeg", "image/png", "image/webp", "image/bmp" };

    public bool IsImageFile(IFormFile file)
    {
        if (file == null || file.Length == 0) return false;
        return _permittedMimeTypes.Contains(file.ContentType.ToLower());
    }

    public async Task<(byte[] FileData, string ContentType, string Extension)> ProcessToWebPAsync(
        IFormFile file,
        int maxSize = 1024,
        int quality = 80)
    {
        if (!IsImageFile(file))
            throw new ArgumentException("Image file is not permitted");

        using var inputStream = new MemoryStream();
        await file.CopyToAsync(inputStream);
        inputStream.Position = 0; // Reset stream position sau khi copy

        // Load ảnh vào bộ nhớ của ImageSharp. Tự động nhận diện format gốc.
        using var image = await Image.LoadAsync(inputStream);

        // 1. Chỉnh lại góc xoay chuẩn theo metadata EXIF của camera
        image.Mutate(x => x.AutoOrient());

        // 2. Tính toán kích thước Resize (Chỉ thu nhỏ, không phóng to)
        var width = image.Width;
        var height = image.Height;

        if (width > maxSize || height > maxSize)
        {
            // Tính tỉ lệ để giữ nguyên Aspect Ratio
            var ratioX = (double)maxSize / width;
            var ratioY = (double)maxSize / height;
            var ratio = Math.Min(ratioX, ratioY);

            var newWidth = (int)(width * ratio);
            var newHeight = (int)(height * ratio);

            // Thực hiện resize với thuật toán Lanczos3 (tốt nhất cho ảnh chi tiết)
            image.Mutate(x => x.Resize(newWidth, newHeight, KnownResamplers.Lanczos3));
        }

        // 3. Cấu hình chất lượng xuất file WebP
        var encoder = new WebpEncoder
        {
            FileFormat = WebpFileFormatType.Lossy,
            Quality = quality
        };

        // 4. Xuất ảnh ra mảng byte
        using var outputStream = new MemoryStream();
        await image.SaveAsWebpAsync(outputStream, encoder);

        return (outputStream.ToArray(), "image/webp", ".webp");
    }
}