using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Presentation.Models.Configurations;
using Presentation.Services.Interfaces;
using Supabase;

namespace Presentation.Common.Utilities;

public class SupabaseStorageUtil : ISupabaseService
{
    private readonly Client _supabaseClient;
    private readonly string _bucketName;
    private readonly ILogger<SupabaseStorageUtil> _logger;

    public SupabaseStorageUtil(
        Client supabaseClient,
        IOptions<SupabaseConfiguration> options,
        ILogger<SupabaseStorageUtil> logger)
    {
        _supabaseClient = supabaseClient ?? throw new ArgumentNullException(nameof(supabaseClient));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));

        if (string.IsNullOrWhiteSpace(options.Value.BucketName))
            throw new ArgumentException("BucketName configuration not found.");

        _bucketName = options.Value.BucketName;
    }

    /// <summary>
    /// Upload file trực tiếp từ form (chưa qua xử lý).
    /// </summary>
    /// <param name="file"></param>
    /// <param name="folderPath"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    /// <exception cref="ArgumentException"></exception>
    public async Task<string> UploadFileAsync(IFormFile file, string folderPath = "", CancellationToken cancellationToken = default)
    {
        if (file == null || file.Length == 0)
        {
            _logger.LogWarning("Yêu cầu upload bị từ chối do file rỗng hoặc null.");
            throw new ArgumentException("File không hợp lệ hoặc rỗng.");
        }

        try
        {
            using var memoryStream = new MemoryStream();
            await file.CopyToAsync(memoryStream, cancellationToken);
            var fileBytes = memoryStream.ToArray();

            var extension = Path.GetExtension(file.FileName);
            return await UploadProcessedFileAsync(fileBytes, file.ContentType, extension, folderPath, cancellationToken);
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation("Người dùng đã hủy tiến trình upload.");
            throw;
        }
    }

    /// <summary>
    /// Upload file từ mảng byte (thường dùng sau khi ảnh đã được xử lý/nén qua ImageSharp).
    /// </summary>
    /// <param name="fileBytes"></param>
    /// <param name="contentType"></param>
    /// <param name="extension"></param>
    /// <param name="folderPath"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    /// <exception cref="ArgumentException"></exception>
    /// <exception cref="Exception"></exception>
    public async Task<string> UploadProcessedFileAsync(byte[] fileBytes, string contentType, string extension, string folderPath = "", CancellationToken cancellationToken = default)
    {
        if (fileBytes == null || fileBytes.Length == 0)
            throw new ArgumentException("Dữ liệu byte rỗng.");

        try
        {
            // Sanitize extension và tạo tên file chuẩn xác
            var safeExtension = extension.StartsWith(".") ? extension : $".{extension}";
            var safeFileName = $"{Guid.NewGuid()}{safeExtension}";

            // Xử lý folder path (bỏ gạch chéo dư thừa)
            var cleanFolderPath = SanitizePath(folderPath);
            var supabasePath = string.IsNullOrEmpty(cleanFolderPath)
                ? safeFileName
                : $"{cleanFolderPath}/{safeFileName}";

            _logger.LogInformation("Bắt đầu upload file lên Supabase. Path: {SupabasePath}, Size: {Size} bytes", supabasePath, fileBytes.Length);

            await _supabaseClient.Storage
                .From(_bucketName)
                .Upload(fileBytes, supabasePath, new Supabase.Storage.FileOptions
                {
                    ContentType = contentType,
                    Upsert = false
                });

            _logger.LogInformation("Upload thành công: {SupabasePath}", supabasePath);
            return supabasePath;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogError(ex, "Lỗi khi upload file lên Supabase Storage.");
            throw new Exception("Quá trình lưu trữ file thất bại. Vui lòng thử lại sau.", ex);
        }
    }

    /// <summary>
    /// Xóa một file trên Supabase Storage.
    /// </summary>
    /// <param name="filePath"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public async Task<bool> DeleteFileAsync(string filePath, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(filePath)) return false;

        try
        {
            // Kiểm tra trạng thái token
            cancellationToken.ThrowIfCancellationRequested();
            var storagePath = GetStoragePath(filePath);

            _logger.LogInformation("Tiến hành xóa file: {FilePath}", storagePath);

            await _supabaseClient.Storage
                .From(_bucketName)
                .Remove(new List<string> { storagePath });

            _logger.LogInformation("Xóa thành công file: {FilePath}", storagePath);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Lỗi khi xóa file trên Supabase. FilePath: {FilePath}", filePath);
            // Trong thực tế, có thể return false thay vì throw exception để luồng chính không bị gián đoạn nếu chỉ là xóa rác
            return false;
        }
    }

    /// <summary>
    /// Thay thế file cũ bằng file mới, giúp dọn dẹp storage.
    /// </summary>
    /// <param name="newFile"></param>
    /// <param name="oldFilePath"></param>
    /// <param name="folderPath"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public async Task<string> ReplaceFileAsync(IFormFile newFile, string oldFilePath, string folderPath = "", CancellationToken cancellationToken = default)
    {
        // 1. Xóa file cũ một cách an toàn (không throw lỗi ra ngoài nếu xóa thất bại)
        if (!string.IsNullOrWhiteSpace(oldFilePath))
        {
            await DeleteFileAsync(oldFilePath, cancellationToken);
        }

        // 2. Upload file mới
        return await UploadFileAsync(newFile, folderPath, cancellationToken);
    }

    /// <summary>
    /// Lấy URL Public (Dành cho Public Bucket).
    /// </summary>
    /// <param name="filePath"></param>
    /// <returns></returns>
    public string GetPublicUrl(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath)) return string.Empty;
        if (Uri.TryCreate(filePath, UriKind.Absolute, out _)) return filePath;

        return _supabaseClient.Storage
            .From(_bucketName)
            .GetPublicUrl(filePath);
    }

    /// <summary>
    /// Tạo URL tạm thời (Signed URL) có thời hạn (Dành cho Private Bucket).
    /// </summary>
    /// <param name="filePath"></param>
    /// <param name="expiresInSeconds"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public async Task<string> CreateSignedUrlAsync(string filePath, int expiresInSeconds = 3600, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(filePath)) return string.Empty;

        try
        {
            cancellationToken.ThrowIfCancellationRequested();

            return await _supabaseClient.Storage
                .From(_bucketName)
                .CreateSignedUrl(filePath, expiresInSeconds);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Lỗi khi tạo Signed URL cho file: {FilePath}", filePath);
            return string.Empty;
        }
    }

    /// <summary>
    /// Helper method: Làm sạch đường dẫn thư mục, loại bỏ các ký tự đặc biệt hoặc dấu gạch chéo dư thừa.
    /// </summary>
    private static string SanitizePath(string folderPath)
    {
        if (string.IsNullOrWhiteSpace(folderPath)) return string.Empty;

        // Thay thế multiple slashes bằng single slash
        var path = Regex.Replace(folderPath.Trim(), @"/+", "/");
        // Xóa dấu gạch chéo ở đầu và cuối
        return path.Trim('/');
    }

    private string GetStoragePath(string filePath)
    {
        var value = filePath.Trim();
        if (!Uri.TryCreate(value, UriKind.Absolute, out var uri))
        {
            return value.TrimStart('/');
        }

        var decodedPath = Uri.UnescapeDataString(uri.AbsolutePath);
        var bucketMarker = $"/{_bucketName}/";
        var bucketIndex = decodedPath.IndexOf(bucketMarker, StringComparison.Ordinal);
        if (bucketIndex < 0)
        {
            _logger.LogWarning("Không thể tách storage path từ URL: {FileUrl}", filePath);
            return value;
        }

        return decodedPath[(bucketIndex + bucketMarker.Length)..].TrimStart('/');
    }
}
