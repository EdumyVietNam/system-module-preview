namespace Presentation.Context.ViewModels;

/// <summary>
/// Kết quả kiểm tra khả dụng của voucher cho một user.
/// </summary>
public class VoucherValidationResultVM
{
    /// <summary>Cho biết voucher có thể áp dụng hay không.</summary>
    public bool IsValid { get; set; }

    /// <summary>Mã lỗi ổn định để controller localize.</summary>
    public string? ErrorCode { get; set; }

    /// <summary>Id voucher hợp lệ.</summary>
    public int? VoucherId { get; set; }

    /// <summary>Số tiền được giảm khi voucher hợp lệ.</summary>
    public decimal DiscountAmount { get; set; }
}
