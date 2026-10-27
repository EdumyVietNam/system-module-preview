namespace Presentation.Services.Exceptions;

/// <summary>
/// Lỗi nghiệp vụ khi khởi chạy engine cấp voucher.
/// </summary>
public sealed class VoucherGrantEngineException : Exception
{
    /// <summary>
    /// Khởi tạo lỗi engine với mã localize và HTTP status tương ứng.
    /// </summary>
    /// <param name="errorCode">Mã lỗi nghiệp vụ.</param>
    /// <param name="statusCode">HTTP status cần trả về.</param>
    public VoucherGrantEngineException(string errorCode, int statusCode)
        : base(errorCode)
    {
        ErrorCode = errorCode;
        StatusCode = statusCode;
    }

    /// <summary>Mã lỗi dùng để localize.</summary>
    public string ErrorCode { get; }

    /// <summary>HTTP status code.</summary>
    public int StatusCode { get; }
}
