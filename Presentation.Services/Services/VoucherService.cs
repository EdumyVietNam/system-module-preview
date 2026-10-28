using Presentation.Models;
using Presentation.Common.Constants;
using Presentation.Context.ViewModels;
using Presentation.Repository.Interfaces;
using Presentation.Services.Interfaces;

namespace Presentation.Services.Services
{
    /// <summary>
    /// Triển khai các thao tác truy vấn và quản trị voucher.
    /// </summary>
    public class VoucherService : EntityServices<Voucher>, IVoucherService
    {
        /// <summary>
        /// Service thao tác với quyền voucher của user.
        /// </summary>
        private readonly IUserVoucherService _userVoucherService;
        /// <summary>
        /// Service đọc ledger reservation và usage của voucher.
        /// </summary>
        private readonly IVoucherUsageService _voucherUsageService;

        /// <summary>
        /// Khởi tạo service voucher cùng các service phụ thuộc.
        /// </summary>
        /// <param name="repository">Repository voucher.</param>
        /// <param name="userVoucherService">Service quyền voucher của user.</param>
        /// <param name="voucherUsageService">Service ledger usage voucher.</param>
        public VoucherService(
            IVoucherRepository repository,
            IUserVoucherService userVoucherService,
            IVoucherUsageService voucherUsageService) : base(repository)
        {
            _userVoucherService = userVoucherService ?? throw new ArgumentNullException(nameof(userVoucherService));
            _voucherUsageService = voucherUsageService ?? throw new ArgumentNullException(nameof(voucherUsageService));
        }

        /// <summary>
        /// Thu hồi tất cả quyền voucher không còn reservation đang hoạt động.
        /// </summary>
        /// <param name="voucherId">Id voucher cần xử lý.</param>
        /// <param name="actorUserId">Id người thực hiện thao tác.</param>
        /// <param name="reason">Lý do thu hồi.</param>
        /// <returns>Counters kết quả thu hồi.</returns>
        public VoucherRevokeResultVM RevokeAllUserVouchers(int voucherId, string actorUserId, string? reason)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(voucherId);
            ArgumentException.ThrowIfNullOrWhiteSpace(actorUserId);

            var grants = _userVoucherService
                .GetMany(x => x.VoucherId == voucherId)
                .ToList();

            var result = new VoucherRevokeResultVM { Total = grants.Count };
            if (grants.Count == 0)
            {
                return result;
            }

            var now = DateTime.UtcNow;
            var reservedUserIds = _voucherUsageService
                .GetMany(x => x.VoucherId == voucherId
                    && x.Status == VoucherUsageStatus.Reserved
                    && (x.ReservedUntil == null || x.ReservedUntil > now))
                .Select(x => x.UserId)
                .ToHashSet(StringComparer.Ordinal);

            var revoked = new List<UserVoucher>();
            foreach (var grant in grants)
            {
                if (grant.RevokedAt.HasValue)
                {
                    result.AlreadyRevoked++;
                    continue;
                }

                if (reservedUserIds.Contains(grant.UserId))
                {
                    result.SkippedReserved++;
                    continue;
                }

                grant.RevokedAt = now;
                grant.RevokedBy = actorUserId;
                grant.RevokeReason = string.IsNullOrWhiteSpace(reason) ? null : reason.Trim();
                revoked.Add(grant);
            }

            if (revoked.Count > 0)
            {
                _userVoucherService.Update(revoked);
                _userVoucherService.SaveChanges();
            }

            result.Revoked = revoked.Count;
            return result;
        }

        /// <summary>
        /// Kiểm tra voucher, quyền sở hữu, quota và điều kiện giá trị đơn hàng.
        /// </summary>
        /// <param name="voucher">Voucher cần kiểm tra.</param>
        /// <param name="userId">Id user đang áp dụng voucher.</param>
        /// <param name="subTotal">Tổng tiền trước giảm giá.</param>
        /// <returns>Kết quả kiểm tra và discount nếu hợp lệ.</returns>
        public VoucherValidationResultVM ValidateVoucher(Voucher? voucher, string userId, decimal subTotal)
        {
            if (voucher == null || string.IsNullOrWhiteSpace(userId))
            {
                return Invalid("voucher_not_found");
            }

            var now = DateTime.UtcNow;
            if (voucher.Status != GeneralStatus.Active)
            {
                return Invalid("voucher_not_found");
            }

            if (voucher.StartDate.HasValue && voucher.StartDate.Value > now)
            {
                return Invalid("voucher_not_started");
            }

            if (voucher.EndDate.HasValue && voucher.EndDate.Value <= now)
            {
                return Invalid("voucher_expired");
            }

            if (voucher.MaxUsage > 0
                && voucher.CurrentUsage + voucher.ReservedUsage >= voucher.MaxUsage)
            {
                return Invalid("voucher_used");
            }

            if (voucher.MinOrderAmount > 0 && subTotal < voucher.MinOrderAmount)
            {
                return Invalid("voucher_min_order_not_met");
            }

            var userVoucher = _userVoucherService
                .GetMany(x => x.UserId == userId
                    && x.VoucherId == voucher.Id
                    && x.RevokedAt == null,
                    query => query.OrderByDescending(x => x.CreatedAt).ThenByDescending(x => x.Id))
                .FirstOrDefault();

            if (userVoucher == null)
            {
                var hasRevokedGrant = _userVoucherService
                    .GetMany(x => x.UserId == userId && x.VoucherId == voucher.Id && x.RevokedAt != null)
                    .Any();
                return Invalid(hasRevokedGrant ? "voucher_revoked" : "voucher_not_assigned");
            }

            if (userVoucher.IsUsed)
            {
                return Invalid("voucher_used");
            }

            if (userVoucher.ExpireAt.HasValue && userVoucher.ExpireAt.Value <= now)
            {
                return Invalid("voucher_expired");
            }

            var hasActiveUsage = _voucherUsageService.GetMany(x =>
                x.VoucherId == voucher.Id
                && x.UserId == userId
                && (x.UserVoucherId == userVoucher.Id || x.UserVoucherId == null)
                && (x.Status == VoucherUsageStatus.Consumed
                    || (x.Status == VoucherUsageStatus.Reserved
                        && (x.ReservedUntil == null || x.ReservedUntil > now)))).Any();
            if (hasActiveUsage)
            {
                return Invalid("voucher_reserved");
            }

            var discount = voucher.DiscountType == 0
                ? Math.Round(subTotal * voucher.DiscountValue / 100m, 2)
                : voucher.DiscountValue;
            if (voucher.MaxDiscountAmount.HasValue)
            {
                discount = Math.Min(discount, voucher.MaxDiscountAmount.Value);
            }

            return new VoucherValidationResultVM
            {
                IsValid = true,
                VoucherId = voucher.Id,
                DiscountAmount = Math.Min(Math.Max(discount, 0), subTotal)
            };
        }

        /// <summary>
        /// Tạo kết quả lỗi voucher theo mã localize.
        /// </summary>
        /// <param name="errorCode">Mã lỗi voucher.</param>
        /// <returns>Kết quả không hợp lệ.</returns>
        private static VoucherValidationResultVM Invalid(string errorCode)
            => new() { IsValid = false, ErrorCode = errorCode };
    }
}
