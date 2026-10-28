using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Presentation.Common.Constants;
using Presentation.Context.CoreDBModelContext;
using Presentation.Models;
using Presentation.Services;
using Presentation.Services.Exceptions;
using Presentation.Services.Interfaces;
using Presentation.Services.Services;
using Xunit;

namespace Presentation.Services.Tests;

/// <summary>
/// Kiểm thử engine cấp voucher hàng loạt theo campaign.
/// </summary>
public sealed class VoucherGrantEngineServiceTests
{
    [Fact]
    public async Task ExecuteAsync_GrantsEligibleUsersAndSkipsInactiveUsers()
    {
        await using var db = CreateDbContext();
        var users = new[]
        {
            new ApplicationUser { Id = "active", Status = GeneralStatus.Active },
            new ApplicationUser { Id = "inactive", Status = GeneralStatus.InActive }
        };
        var voucher = CreateVoucher();
        var campaign = CreateCampaign(voucher.Id);
        var granted = new List<UserVoucher>();
        var results = new List<VoucherGrantCampaignResult>();

        var userVoucherService = CreateService<IUserVoucherService, UserVoucher>([]);
        userVoucherService.Setup(x => x.Add(It.IsAny<UserVoucher>()))
            .Callback<UserVoucher>(granted.Add);
        var resultService = CreateService<IVoucherGrantCampaignResultService, VoucherGrantCampaignResult>([]);
        resultService.Setup(x => x.Add(It.IsAny<VoucherGrantCampaignResult>()))
            .Callback<VoucherGrantCampaignResult>(results.Add);

        var engine = CreateEngine(
            db,
            users,
            voucher,
            campaign,
            new VoucherGrantRules { CampaignId = campaign.Id },
            userVoucherService,
            resultService);

        var result = await engine.ExecuteAsync(campaign.Id, "admin");

        Assert.Equal(2, result.TotalUsers);
        Assert.Equal(1, result.GrantedCount);
        Assert.Equal(0, result.AlreadyGrantedCount);
        Assert.Equal(1, result.SkippedCount);
        Assert.Empty(result.FailedUserIds);
        Assert.Single(granted);
        Assert.Equal("active", granted[0].UserId);
        Assert.Equal(voucher.Id, granted[0].VoucherId);
        Assert.Equal(campaign.Id, granted[0].GrantCampaignId);
        Assert.Equal(VoucherGrantSource.Campaign, granted[0].GrantSource);
        Assert.Equal(2, results.Count);
    }

    [Fact]
    public async Task ExecuteAsync_RejectsCampaignWithExistingResult()
    {
        await using var db = CreateDbContext();
        var voucher = CreateVoucher();
        var campaign = CreateCampaign(voucher.Id);
        var existingResult = new VoucherGrantCampaignResult
        {
            CampaignId = campaign.Id,
            UserId = "already-processed",
            Status = VoucherGrantCampaignResultStatus.Granted
        };
        var resultService = CreateService<IVoucherGrantCampaignResultService, VoucherGrantCampaignResult>([existingResult]);

        var engine = CreateEngine(
            db,
            [new ApplicationUser { Id = "user", Status = GeneralStatus.Active }],
            voucher,
            campaign,
            new VoucherGrantRules { CampaignId = campaign.Id },
            CreateService<IUserVoucherService, UserVoucher>([]),
            resultService);

        var exception = await Assert.ThrowsAsync<VoucherGrantEngineException>(
            () => engine.ExecuteAsync(campaign.Id, "admin"));

        Assert.Equal("voucher_grant_campaign_already_processed", exception.ErrorCode);
        Assert.Equal(409, exception.StatusCode);
    }

    [Fact]
    public async Task ExecuteAsync_RegrantsVoucherWhenPreviousGrantWasRevokedAfterUse()
    {
        await using var db = CreateDbContext();
        var voucher = CreateVoucher();
        var campaign = CreateCampaign(voucher.Id);
        var previousGrant = new UserVoucher
        {
            UserId = "user",
            VoucherId = voucher.Id,
            IsUsed = true,
            RevokedAt = DateTime.UtcNow.AddMinutes(-1)
        };
        var granted = new List<UserVoucher>();
        var userVoucherService = CreateService<IUserVoucherService, UserVoucher>([previousGrant]);
        userVoucherService.Setup(x => x.Add(It.IsAny<UserVoucher>()))
            .Callback<UserVoucher>(granted.Add);

        var engine = CreateEngine(
            db,
            [new ApplicationUser { Id = "user", Status = GeneralStatus.Active }],
            voucher,
            campaign,
            new VoucherGrantRules { CampaignId = campaign.Id },
            userVoucherService,
            CreateService<IVoucherGrantCampaignResultService, VoucherGrantCampaignResult>([]));

        var result = await engine.ExecuteAsync(campaign.Id, "admin");

        Assert.Equal(1, result.GrantedCount);
        Assert.Empty(result.FailedUserIds);
        var newGrant = Assert.Single(granted);
        Assert.Equal("user", newGrant.UserId);
        Assert.False(newGrant.IsUsed);
        Assert.Null(newGrant.RevokedAt);
        Assert.NotSame(previousGrant, newGrant);
    }

    [Fact]
    public async Task ExecuteAsync_RetriesOnlyTransientUserFailureAndSucceedsOnFourthAttempt()
    {
        await using var db = CreateDbContext();
        var voucher = CreateVoucher();
        var campaign = CreateCampaign(voucher.Id);
        var userVoucherService = CreateService<IUserVoucherService, UserVoucher>([]);
        var attempts = 0;
        userVoucherService.Setup(x => x.SaveChanges())
            .Callback(() =>
            {
                attempts++;
                if (attempts <= 3)
                {
                    throw new DbUpdateConcurrencyException("transient failure");
                }
            });

        var engine = CreateEngine(
            db,
            [new ApplicationUser { Id = "retry-user", Status = GeneralStatus.Active }],
            voucher,
            campaign,
            new VoucherGrantRules { CampaignId = campaign.Id },
            userVoucherService,
            CreateService<IVoucherGrantCampaignResultService, VoucherGrantCampaignResult>([]));

        var result = await engine.ExecuteAsync(campaign.Id, "admin");

        Assert.Equal(4, attempts);
        Assert.Equal(1, result.GrantedCount);
        Assert.Equal(1, result.RetriedUserCount);
        Assert.Empty(result.FailedUserIds);
    }

    private static VoucherGrantEngineService CreateEngine(
        ApplicationDbContext db,
        IEnumerable<ApplicationUser> users,
        Voucher voucher,
        VoucherGrantCampaign campaign,
        VoucherGrantRules rules,
        Mock<IUserVoucherService> userVoucherService,
        Mock<IVoucherGrantCampaignResultService> resultService)
    {
        var userService = CreateService<IUserService, ApplicationUser>(users);
        var voucherService = CreateService<IVoucherService, Voucher>([voucher]);
        var campaignService = CreateService<IVoucherGrantCampaignService, VoucherGrantCampaign>([campaign]);
        var rulesService = CreateService<IVoucherGrantRulesService, VoucherGrantRules>([rules]);
        var enrollmentService = CreateService<IEnrollmentService, Enrollment>([]);
        var examEnrollmentService = CreateService<IExamEnrollmentService, ExamEnrollment>([]);
        var certificateService = CreateService<ICertificateService, Certificate>([]);
        var paymentOrderService = CreateService<IPaymentOrderService, PaymentOrder>([]);
        var courseService = CreateService<ICourseService, Course>([]);
        var examService = CreateService<IExamService, Exam>([]);

        return new VoucherGrantEngineService(
            db,
            NullLogger<VoucherGrantEngineService>.Instance,
            userService.Object,
            voucherService.Object,
            userVoucherService.Object,
            campaignService.Object,
            rulesService.Object,
            resultService.Object,
            enrollmentService.Object,
            examEnrollmentService.Object,
            certificateService.Object,
            paymentOrderService.Object,
            courseService.Object,
            examService.Object);
    }

    private static Mock<TService> CreateService<TService, TEntity>(IEnumerable<TEntity> entities)
        where TService : class, IEntityServices<TEntity>
        where TEntity : class
    {
        var mock = new Mock<TService>();
        mock.Setup(x => x.GetMany(
                It.IsAny<Expression<Func<TEntity, bool>>>(),
                It.IsAny<Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>>()))
            .Returns((Expression<Func<TEntity, bool>> predicate,
                Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> _) =>
                entities.AsQueryable().Where(predicate));
        return mock;
    }

    private static Voucher CreateVoucher()
        => new()
        {
            Id = 10,
            Status = GeneralStatus.Active,
            EndDate = DateTime.UtcNow.AddDays(1)
        };

    private static VoucherGrantCampaign CreateCampaign(int voucherId)
        => new()
        {
            Id = 20,
            VoucherId = voucherId,
            Status = GeneralStatus.Active,
            BusinessStatus = BusinessStatus.Published
        };

    private static ApplicationDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new ApplicationDbContext(options);
    }
}
