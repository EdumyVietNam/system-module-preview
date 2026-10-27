using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Presentation.Common.Constants;
using Presentation.Context.CoreDBModelContext;
using Presentation.Context.ViewModels;
using Presentation.Models;
using Presentation.Services.Exceptions;
using Presentation.Services.Interfaces;

namespace Presentation.Services.Services;

/// <summary>
/// Engine đánh giá user và cấp voucher theo campaign trong một phiên đồng bộ.
/// </summary>
public sealed class VoucherGrantEngineService : IVoucherGrantEngineService
{
    /// <summary>Số lần retry tối đa sau lần xử lý đầu tiên.</summary>
    private const int MaxRetries = 3;
    /// <summary>Mã kết quả user không đạt rules.</summary>
    private const string RuleNotMatched = "grant_rule_not_matched";
    /// <summary>Mã kết quả user không còn active.</summary>
    private const string UserInactive = "user_inactive";
    /// <summary>Mã kết quả user đã có quyền voucher.</summary>
    private const string VoucherAlreadyGranted = "voucher_already_granted";
    /// <summary>Mã kết quả lỗi sau khi hết retry.</summary>
    private const string ProcessingFailed = "grant_processing_failed";

    /// <summary>DbContext dùng để clear tracking sau lỗi retry.</summary>
    private readonly ApplicationDbContext _dbContext;
    /// <summary>Logger của engine.</summary>
    private readonly ILogger<VoucherGrantEngineService> _logger;
    /// <summary>Service truy vấn user.</summary>
    private readonly IUserService _userService;
    /// <summary>Service truy vấn voucher.</summary>
    private readonly IVoucherService _voucherService;
    /// <summary>Service ghi quyền voucher.</summary>
    private readonly IUserVoucherService _userVoucherService;
    /// <summary>Service truy vấn campaign.</summary>
    private readonly IVoucherGrantCampaignService _campaignService;
    /// <summary>Service truy vấn rules.</summary>
    private readonly IVoucherGrantRulesService _rulesService;
    /// <summary>Service ghi kết quả campaign.</summary>
    private readonly IVoucherGrantCampaignResultService _resultService;
    /// <summary>Service truy vấn ghi danh khóa học.</summary>
    private readonly IEnrollmentService _enrollmentService;
    /// <summary>Service truy vấn ghi danh đề thi.</summary>
    private readonly IExamEnrollmentService _examEnrollmentService;
    /// <summary>Service truy vấn chứng chỉ.</summary>
    private readonly ICertificateService _certificateService;
    /// <summary>Service truy vấn đơn thanh toán.</summary>
    private readonly IPaymentOrderService _paymentOrderService;
    /// <summary>Service truy vấn khóa học đã Published.</summary>
    private readonly ICourseService _courseService;
    /// <summary>Service truy vấn đề thi đã Published.</summary>
    private readonly IExamService _examService;

    /// <summary>
    /// Khởi tạo engine và các service đọc dữ liệu điều kiện cấp voucher.
    /// </summary>
    public VoucherGrantEngineService(
        ApplicationDbContext dbContext,
        ILogger<VoucherGrantEngineService> logger,
        IUserService userService,
        IVoucherService voucherService,
        IUserVoucherService userVoucherService,
        IVoucherGrantCampaignService campaignService,
        IVoucherGrantRulesService rulesService,
        IVoucherGrantCampaignResultService resultService,
        IEnrollmentService enrollmentService,
        IExamEnrollmentService examEnrollmentService,
        ICertificateService certificateService,
        IPaymentOrderService paymentOrderService,
        ICourseService courseService,
        IExamService examService)
    {
        _dbContext = dbContext;
        _logger = logger;
        _userService = userService;
        _voucherService = voucherService;
        _userVoucherService = userVoucherService;
        _campaignService = campaignService;
        _rulesService = rulesService;
        _resultService = resultService;
        _enrollmentService = enrollmentService;
        _examEnrollmentService = examEnrollmentService;
        _certificateService = certificateService;
        _paymentOrderService = paymentOrderService;
        _courseService = courseService;
        _examService = examService;
    }

    /// <inheritdoc />
    public Task<VoucherGrantExecutionResultVM> ExecuteAsync(
        int campaignId,
        string actorUserId,
        CancellationToken cancellationToken = default)
    {
        if (campaignId <= 0)
        {
            throw new VoucherGrantEngineException("voucher_grant_invalid_request", StatusCodes.Status400BadRequest);
        }

        if (string.IsNullOrWhiteSpace(actorUserId))
        {
            throw new VoucherGrantEngineException("voucher_grant_unauthorized", StatusCodes.Status401Unauthorized);
        }

        return Task.FromResult(ExecuteSynchronously(campaignId, actorUserId, cancellationToken));
    }

    private VoucherGrantExecutionResultVM ExecuteSynchronously(
        int campaignId,
        string actorUserId,
        CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        var campaign = _campaignService
            .GetMany(x => x.Id == campaignId && x.Status == GeneralStatus.Active)
            .FirstOrDefault();
        if (campaign == null)
        {
            throw new VoucherGrantEngineException(
                "voucher_grant_campaign_not_found",
                StatusCodes.Status404NotFound);
        }

        if (campaign.BusinessStatus != BusinessStatus.Published)
        {
            throw new VoucherGrantEngineException(
                "voucher_grant_campaign_not_published",
                StatusCodes.Status400BadRequest);
        }

        if (_resultService.GetMany(x => x.CampaignId == campaignId).Any())
        {
            throw new VoucherGrantEngineException(
                "voucher_grant_campaign_already_processed",
                StatusCodes.Status409Conflict);
        }

        var voucher = _voucherService
            .GetMany(x => x.Id == campaign.VoucherId && x.Status != GeneralStatus.Deleted)
            .FirstOrDefault();
        if (voucher == null)
        {
            throw new VoucherGrantEngineException(
                "voucher_grant_voucher_not_found",
                StatusCodes.Status404NotFound);
        }

        if (voucher.Status != GeneralStatus.Active)
        {
            throw new VoucherGrantEngineException(
                "voucher_grant_voucher_inactive",
                StatusCodes.Status400BadRequest);
        }

        if (voucher.EndDate.HasValue && voucher.EndDate.Value <= now)
        {
            throw new VoucherGrantEngineException(
                "voucher_grant_voucher_expired",
                StatusCodes.Status400BadRequest);
        }

        var rules = _rulesService
            .GetMany(x => x.CampaignId == campaignId && x.Status == GeneralStatus.Active)
            .FirstOrDefault();
        if (rules == null)
        {
            throw new VoucherGrantEngineException(
                "voucher_grant_rules_not_found",
                StatusCodes.Status400BadRequest);
        }

        var users = _userService.GetMany(_ => true).ToList();
        var metrics = LoadMetrics(rules, now);
        var existingVoucherUserIds = _userVoucherService
            .GetMany(x => x.VoucherId == voucher.Id)
            .Select(x => x.UserId)
            .ToHashSet(StringComparer.Ordinal);

        var result = new VoucherGrantExecutionResultVM
        {
            CampaignId = campaignId,
            TotalUsers = users.Count
        };
        var retryUsers = new List<ApplicationUser>();
        var retriedUsers = new HashSet<string>(StringComparer.Ordinal);

        foreach (var user in users)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var outcome = ProcessUser(user, campaignId, voucher, rules, metrics, existingVoucherUserIds, actorUserId, now);
            HandleOutcome(outcome, result, retryUsers, retriedUsers, cancellationToken);
        }

        for (var retryRound = 1; retryRound <= MaxRetries && retryUsers.Count > 0; retryRound++)
        {
            var currentRetryUsers = retryUsers;
            retryUsers = new List<ApplicationUser>();
            foreach (var user in currentRetryUsers)
            {
                cancellationToken.ThrowIfCancellationRequested();
                var outcome = ProcessUser(user, campaignId, voucher, rules, metrics, existingVoucherUserIds, actorUserId, now);
                HandleOutcome(outcome, result, retryUsers, retriedUsers, cancellationToken, retryRound == MaxRetries);
            }
        }

        result.RetriedUserCount = retriedUsers.Count;
        return result;
    }

    private void HandleOutcome(
        UserProcessingOutcome outcome,
        VoucherGrantExecutionResultVM result,
        ICollection<ApplicationUser> retryUsers,
        ISet<string> retriedUsers,
        CancellationToken cancellationToken,
        bool isFinalRetry = false)
    {
        switch (outcome.Kind)
        {
            case UserProcessingOutcomeKind.Granted:
                result.GrantedCount++;
                return;
            case UserProcessingOutcomeKind.AlreadyGranted:
                result.AlreadyGrantedCount++;
                return;
            case UserProcessingOutcomeKind.Skipped:
                result.SkippedCount++;
                return;
            case UserProcessingOutcomeKind.TransientFailure:
                if (!isFinalRetry)
                {
                    retryUsers.Add(outcome.User);
                    retriedUsers.Add(outcome.User.Id);
                    return;
                }

                PersistFailedResult(outcome.User.Id, outcome.CampaignId, cancellationToken);
                result.FailedCount++;
                result.FailedUserIds.Add(outcome.User.Id);
                return;
            case UserProcessingOutcomeKind.Failed:
                PersistFailedResult(outcome.User.Id, outcome.CampaignId, cancellationToken);
                result.FailedCount++;
                result.FailedUserIds.Add(outcome.User.Id);
                return;
            default:
                throw new ArgumentOutOfRangeException();
        }
    }

    private UserProcessingOutcome ProcessUser(
        ApplicationUser user,
        int campaignId,
        Voucher voucher,
        VoucherGrantRules rules,
        GrantMetrics metrics,
        ISet<string> existingVoucherUserIds,
        string actorUserId,
        DateTime now)
    {
        try
        {
            if (user.Status != GeneralStatus.Active)
            {
                AddResult(campaignId, user.Id, VoucherGrantCampaignResultStatus.Skipped, UserInactive, null, now);
                return UserProcessingOutcome.Skipped(user, campaignId);
            }

            if (!MatchesRules(user, rules, metrics, now))
            {
                AddResult(campaignId, user.Id, VoucherGrantCampaignResultStatus.Skipped, RuleNotMatched, null, now);
                return UserProcessingOutcome.Skipped(user, campaignId);
            }

            if (existingVoucherUserIds.Contains(user.Id))
            {
                AddResult(campaignId, user.Id, VoucherGrantCampaignResultStatus.AlreadyGranted, VoucherAlreadyGranted, null, now);
                return UserProcessingOutcome.AlreadyGranted(user, campaignId);
            }

            var userVoucher = new UserVoucher
            {
                UserId = user.Id,
                VoucherId = voucher.Id,
                GrantCampaignId = campaignId,
                GrantSource = VoucherGrantSource.Campaign,
                GrantedBy = actorUserId,
                CreatedAt = now,
                ExpireAt = voucher.EndDate,
                IsUsed = false
            };
            var grantResult = new VoucherGrantCampaignResult
            {
                CampaignId = campaignId,
                UserId = user.Id,
                Status = VoucherGrantCampaignResultStatus.Granted,
                ProcessedAt = now,
                GrantedAt = now
            };
            _userVoucherService.Add(userVoucher);
            _resultService.Add(grantResult);
            _userVoucherService.SaveChanges();
            existingVoucherUserIds.Add(user.Id);
            return UserProcessingOutcome.Granted(user, campaignId);
        }
        catch (Exception exception) when (IsTransient(exception))
        {
            _logger.LogWarning(exception, "Transient voucher grant failure for user {UserId}, campaign {CampaignId}", user.Id, campaignId);
            _dbContext.ChangeTracker.Clear();
            return UserProcessingOutcome.TransientFailure(user, campaignId);
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Voucher grant failure for user {UserId}, campaign {CampaignId}", user.Id, campaignId);
            _dbContext.ChangeTracker.Clear();
            return UserProcessingOutcome.Failed(user, campaignId);
        }
    }

    private void AddResult(
        int campaignId,
        string userId,
        VoucherGrantCampaignResultStatus status,
        string reasonCode,
        DateTime? grantedAt,
        DateTime processedAt)
    {
        _resultService.Add(new VoucherGrantCampaignResult
        {
            CampaignId = campaignId,
            UserId = userId,
            Status = status,
            ReasonCode = reasonCode,
            ProcessedAt = processedAt,
            GrantedAt = grantedAt
        });
        _resultService.SaveChanges();
    }

    private void PersistFailedResult(string userId, int campaignId, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        try
        {
            AddResult(campaignId, userId, VoucherGrantCampaignResultStatus.Failed, ProcessingFailed, null, DateTime.UtcNow);
        }
        catch (Exception exception)
        {
            _dbContext.ChangeTracker.Clear();
            _logger.LogError(exception, "Unable to persist failed voucher grant result for user {UserId}, campaign {CampaignId}", userId, campaignId);
            throw;
        }
    }

    private GrantMetrics LoadMetrics(VoucherGrantRules rules, DateTime now)
    {
        var enrollments = _enrollmentService.GetMany(x => x.Status == GeneralStatus.Active).ToList();
        var examEnrollments = _examEnrollmentService.GetMany(x => x.Status == GeneralStatus.Active).ToList();
        var certificates = _certificateService.GetMany(_ => true).ToList();
        var paidOrders = _paymentOrderService
            .GetMany(x => x.OrderStatus == OrderStatus.Paid && x.PaidAt.HasValue)
            .ToList();
        var courses = _courseService
            .GetMany(x => x.Status == GeneralStatus.Active && x.BusinessStatus == BusinessStatus.Published)
            .ToList();
        var exams = _examService
            .GetMany(x => x.Status == GeneralStatus.Active && x.BusinessStatus == BusinessStatus.Published)
            .ToList();

        return new GrantMetrics(
            enrollments.GroupBy(x => x.UserId).ToDictionary(x => x.Key, x => x.Count(), StringComparer.Ordinal),
            examEnrollments.GroupBy(x => x.UserId).ToDictionary(x => x.Key, x => x.Count(), StringComparer.Ordinal),
            certificates.GroupBy(x => x.UserId).ToDictionary(x => x.Key, x => x.Count(), StringComparer.Ordinal),
            paidOrders
                .Where(x => IsInRange(x.PaidAt!.Value, rules.PaidAmount?.PaidFromUtc, rules.PaidAmount?.PaidToUtc))
                .GroupBy(x => x.UserId)
                .ToDictionary(x => x.Key, x => x.Sum(item => item.TotalAmount), StringComparer.Ordinal),
            courses.GroupBy(x => x.CreatorId).ToDictionary(x => x.Key, x => x.Count(), StringComparer.Ordinal),
            exams.GroupBy(x => x.CreatorId).ToDictionary(x => x.Key, x => x.Count(), StringComparer.Ordinal));
    }

    private static bool MatchesRules(ApplicationUser user, VoucherGrantRules rules, GrantMetrics metrics, DateTime now)
    {
        if (rules.RegisteredFromUtc.HasValue && user.CreatedAt < rules.RegisteredFromUtc.Value)
            return false;
        if (rules.RegisteredToUtc.HasValue && user.CreatedAt >= rules.RegisteredToUtc.Value)
            return false;

        var courses = metrics.EnrolledCourses.GetValueOrDefault(user.Id);
        var exams = metrics.EnrolledExams.GetValueOrDefault(user.Id);
        var products = courses + exams;
        var certificates = metrics.Certificates.GetValueOrDefault(user.Id);
        var paidAmount = metrics.PaidAmounts.GetValueOrDefault(user.Id);
        var publishedCourses = metrics.PublishedCourses.GetValueOrDefault(user.Id);
        var publishedExams = metrics.PublishedExams.GetValueOrDefault(user.Id);

        return MatchesRange(courses, rules.EnrolledCourses)
            && MatchesRange(exams, rules.EnrolledExams)
            && MatchesRange(products, rules.EnrolledProductsTotal)
            && MatchesRange(certificates, rules.CertificateCount)
            && MatchesAmount(paidAmount, rules.PaidAmount)
            && MatchesRange(publishedCourses, rules.PublishedCourses)
            && MatchesRange(publishedExams, rules.PublishedExams)
            && MatchesRange(publishedCourses + publishedExams, rules.PublishedProductsTotal);
    }

    private static bool MatchesRange(int value, VoucherGrantRange? range)
        => range == null
            || (!range.Min.HasValue || value >= range.Min.Value)
            && (!range.Max.HasValue || value <= range.Max.Value);

    private static bool MatchesAmount(decimal value, VoucherGrantPaidAmountRule? rule)
        => rule == null
            || (!rule.Min.HasValue || value >= rule.Min.Value)
            && (!rule.Max.HasValue || value <= rule.Max.Value);

    private static bool IsInRange(DateTime value, DateTime? from, DateTime? to)
        => (!from.HasValue || value >= from.Value) && (!to.HasValue || value < to.Value);

    private static bool IsTransient(Exception exception)
        => exception is TimeoutException
            || exception is DbUpdateConcurrencyException
            || exception is DbUpdateException;

    private sealed record GrantMetrics(
        Dictionary<string, int> EnrolledCourses,
        Dictionary<string, int> EnrolledExams,
        Dictionary<string, int> Certificates,
        Dictionary<string, decimal> PaidAmounts,
        Dictionary<string, int> PublishedCourses,
        Dictionary<string, int> PublishedExams);

    private enum UserProcessingOutcomeKind
    {
        Granted,
        AlreadyGranted,
        Skipped,
        TransientFailure,
        Failed
    }

    private sealed record UserProcessingOutcome(
        ApplicationUser User,
        int CampaignId,
        UserProcessingOutcomeKind Kind)
    {
        public static UserProcessingOutcome Granted(ApplicationUser user, int campaignId)
            => new(user, campaignId, UserProcessingOutcomeKind.Granted);

        public static UserProcessingOutcome AlreadyGranted(ApplicationUser user, int campaignId)
            => new(user, campaignId, UserProcessingOutcomeKind.AlreadyGranted);

        public static UserProcessingOutcome Skipped(ApplicationUser user, int campaignId)
            => new(user, campaignId, UserProcessingOutcomeKind.Skipped);

        public static UserProcessingOutcome TransientFailure(ApplicationUser user, int campaignId)
            => new(user, campaignId, UserProcessingOutcomeKind.TransientFailure);

        public static UserProcessingOutcome Failed(ApplicationUser user, int campaignId)
            => new(user, campaignId, UserProcessingOutcomeKind.Failed);
    }
}
