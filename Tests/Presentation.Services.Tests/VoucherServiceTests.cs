using System.Linq.Expressions;
using Moq;
using Presentation.Common.Constants;
using Presentation.Models;
using Presentation.Repository.Interfaces;
using Presentation.Services.Interfaces;
using Presentation.Services.Services;
using Xunit;

namespace Presentation.Services.Tests;

/// <summary>
/// Kiểm thử nghiệp vụ thu hồi quyền voucher.
/// </summary>
public sealed class VoucherServiceTests
{
    /// <summary>
    /// Đảm bảo revoke cập nhật cả quyền đã dùng, nhưng không đụng reservation đang hoạt động.
    /// </summary>
    [Fact]
    public void RevokeAllUserVouchers_RevokesEligibleAndUsedAndSkipsReserved()
    {
        var grants = new List<UserVoucher>
        {
            new() { UserId = "eligible", VoucherId = 10 },
            new() { UserId = "used", VoucherId = 10, IsUsed = true },
            new() { UserId = "reserved", VoucherId = 10 },
            new() { UserId = "revoked", VoucherId = 10, RevokedAt = DateTime.UtcNow }
        };
        var usages = new List<VoucherUsage>
        {
            new() { UserId = "reserved", VoucherId = 10, Status = VoucherUsageStatus.Reserved,
                ReservedUntil = DateTime.UtcNow.AddMinutes(5) }
        };

        var voucherRepository = new Mock<IVoucherRepository>();
        var userVoucherService = new Mock<IUserVoucherService>();
        var usageService = new Mock<IVoucherUsageService>();
        userVoucherService
            .Setup(x => x.GetMany(It.IsAny<Expression<Func<UserVoucher, bool>>>(),
                It.IsAny<Func<IQueryable<UserVoucher>, IOrderedQueryable<UserVoucher>>>()))
            .Returns((Expression<Func<UserVoucher, bool>> predicate,
                Func<IQueryable<UserVoucher>, IOrderedQueryable<UserVoucher>> _) => grants.AsQueryable().Where(predicate));
        usageService
            .Setup(x => x.GetMany(It.IsAny<Expression<Func<VoucherUsage, bool>>>(),
                It.IsAny<Func<IQueryable<VoucherUsage>, IOrderedQueryable<VoucherUsage>>>()))
            .Returns((Expression<Func<VoucherUsage, bool>> predicate,
                Func<IQueryable<VoucherUsage>, IOrderedQueryable<VoucherUsage>> _) => usages.AsQueryable().Where(predicate));

        var service = new VoucherService(voucherRepository.Object, userVoucherService.Object, usageService.Object);
        var result = service.RevokeAllUserVouchers(10, "admin", "expired campaign");

        Assert.Equal(4, result.Total);
        Assert.Equal(2, result.Revoked);
        Assert.Equal(0, result.SkippedUsed);
        Assert.Equal(1, result.SkippedReserved);
        Assert.Equal(1, result.AlreadyRevoked);
        Assert.Equal("admin", grants[0].RevokedBy);
        Assert.Equal("expired campaign", grants[0].RevokeReason);
        userVoucherService.Verify(x => x.Update(It.Is<IEnumerable<UserVoucher>>(items => items.Count() == 2
            && items.Contains(grants[0])
            && items.Contains(grants[1]))), Times.Once);
        userVoucherService.Verify(x => x.SaveChanges(), Times.Once);
    }

    /// <summary>
    /// Đảm bảo voucher được cấp hợp lệ trả đúng số tiền giảm theo phần trăm và trần giảm.
    /// </summary>
    [Fact]
    public void ValidateVoucher_ReturnsDiscountForEligibleUserVoucher()
    {
        var userVouchers = new List<UserVoucher>
        {
            new() { UserId = "user-1", VoucherId = 12 }
        };
        var usages = new List<VoucherUsage>();
        var userVoucherService = CreateUserVoucherService(userVouchers);
        var usageService = CreateUsageService(usages);
        var service = new VoucherService(
            new Mock<IVoucherRepository>().Object,
            userVoucherService.Object,
            usageService.Object);

        var result = service.ValidateVoucher(
            new Voucher
            {
                Id = 12,
                Status = GeneralStatus.Active,
                DiscountType = 0,
                DiscountValue = 20,
                MaxDiscountAmount = 15,
                MinOrderAmount = 50
            },
            "user-1",
            100);

        Assert.True(result.IsValid);
        Assert.Equal(12, result.VoucherId);
        Assert.Equal(15m, result.DiscountAmount);
        Assert.Null(result.ErrorCode);
    }

    /// <summary>
    /// Đảm bảo voucher đã bị thu hồi trả mã lỗi ổn định để controller localize.
    /// </summary>
    [Fact]
    public void ValidateVoucher_ReturnsRevokedError()
    {
        var userVouchers = new List<UserVoucher>
        {
            new() { UserId = "user-1", VoucherId = 12, RevokedAt = DateTime.UtcNow }
        };
        var userVoucherService = CreateUserVoucherService(userVouchers);
        var usageService = CreateUsageService([]);
        var service = new VoucherService(
            new Mock<IVoucherRepository>().Object,
            userVoucherService.Object,
            usageService.Object);

        var result = service.ValidateVoucher(
            new Voucher { Id = 12, Status = GeneralStatus.Active },
            "user-1",
            100);

        Assert.False(result.IsValid);
        Assert.Equal("voucher_revoked", result.ErrorCode);
    }

    [Fact]
    public void ValidateVoucher_AllowsNewGrantAfterOlderGrantWasConsumedAndRevoked()
    {
        var userVouchers = new List<UserVoucher>
        {
            new() { Id = 1, UserId = "user-1", VoucherId = 12, IsUsed = true, RevokedAt = DateTime.UtcNow.AddMinutes(-1) },
            new() { Id = 2, UserId = "user-1", VoucherId = 12 }
        };
        var usages = new List<VoucherUsage>
        {
            new() { UserId = "user-1", VoucherId = 12, UserVoucherId = 1, Status = VoucherUsageStatus.Consumed }
        };
        var userVoucherService = CreateUserVoucherService(userVouchers);
        var usageService = CreateUsageService(usages);
        var voucherService = new VoucherService(
            new Mock<IVoucherRepository>().Object,
            userVoucherService.Object,
            usageService.Object);

        var result = voucherService.ValidateVoucher(
            new Voucher { Id = 12, Status = GeneralStatus.Active, EndDate = DateTime.UtcNow.AddDays(1) },
            "user-1",
            100m);

        Assert.True(result.IsValid);
    }

    private static Mock<IUserVoucherService> CreateUserVoucherService(IEnumerable<UserVoucher> userVouchers)
    {
        var mock = new Mock<IUserVoucherService>();
        mock.Setup(x => x.GetMany(
                It.IsAny<Expression<Func<UserVoucher, bool>>>(),
                It.IsAny<Func<IQueryable<UserVoucher>, IOrderedQueryable<UserVoucher>>>()))
            .Returns((Expression<Func<UserVoucher, bool>> predicate,
                Func<IQueryable<UserVoucher>, IOrderedQueryable<UserVoucher>> _) =>
                userVouchers.AsQueryable().Where(predicate));
        return mock;
    }

    private static Mock<IVoucherUsageService> CreateUsageService(IEnumerable<VoucherUsage> usages)
    {
        var mock = new Mock<IVoucherUsageService>();
        mock.Setup(x => x.GetMany(
                It.IsAny<Expression<Func<VoucherUsage, bool>>>(),
                It.IsAny<Func<IQueryable<VoucherUsage>, IOrderedQueryable<VoucherUsage>>>()))
            .Returns((Expression<Func<VoucherUsage, bool>> predicate,
                Func<IQueryable<VoucherUsage>, IOrderedQueryable<VoucherUsage>> _) =>
                usages.AsQueryable().Where(predicate));
        return mock;
    }
}
