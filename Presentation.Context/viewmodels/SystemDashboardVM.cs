using Presentation.Common.Constants;

namespace Presentation.Context.ViewModels;

public sealed class SystemDashboardVM
{
    public DateTime GeneratedAtUtc { get; set; }
    public required SystemDashboardRangeVM Range { get; set; }
    public required SystemDashboardKpiVM Kpis { get; set; }
    public required SystemDashboardRevenueTrendVM RevenueTrend { get; set; }
    public IReadOnlyList<SystemDashboardTransactionVM> RecentTransactions { get; set; }
        = Array.Empty<SystemDashboardTransactionVM>();
    public required SystemDashboardQueueVM ProcessingQueue { get; set; }
    public IReadOnlyList<SystemDashboardRoleVM> RoleDistribution { get; set; }
        = Array.Empty<SystemDashboardRoleVM>();
}

public sealed class SystemDashboardRangeVM
{
    public DateTime StartUtc { get; set; }
    public DateTime EndUtc { get; set; }
    public DateTime ComparisonStartUtc { get; set; }
    public DateTime ComparisonEndUtc { get; set; }
    public string Granularity { get; set; } = "day";
}

public sealed class SystemDashboardKpiVM
{
    public int TotalUsers { get; set; }
    public int NewUsers { get; set; }
    public decimal? NewUsersChangePercent { get; set; }
    public int ActiveContent { get; set; }
    public int NewContent { get; set; }
    public decimal Revenue { get; set; }
    public decimal? RevenueChangePercent { get; set; }
    public int PendingActions { get; set; }
    public int NewPendingActionsLast24Hours { get; set; }
}

public sealed class SystemDashboardRevenueTrendVM
{
    public decimal TotalRevenue { get; set; }
    public decimal ComparisonRevenue { get; set; }
    public decimal? ChangePercent { get; set; }
    public IReadOnlyList<SystemDashboardRevenuePointVM> Points { get; set; }
        = Array.Empty<SystemDashboardRevenuePointVM>();
}

public sealed class SystemDashboardRevenuePointVM
{
    public DateTime BucketStartUtc { get; set; }
    public DateTime ComparisonBucketStartUtc { get; set; }
    public decimal Revenue { get; set; }
    public decimal ComparisonRevenue { get; set; }
}

public sealed class SystemDashboardTransactionVM
{
    public int Id { get; set; }
    public int? PaymentOrderId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string? Gateway { get; set; }
    public string? UserFullName { get; set; }
    public string? UserEmail { get; set; }
    public DateTime OccurredAtUtc { get; set; }
    public decimal Amount { get; set; }
    public TransactionProcessStatus ProcessStatus { get; set; }
}

public sealed class SystemDashboardQueueVM
{
    public int PendingInstructorRequests { get; set; }
    public int UnreconciledTransactions { get; set; }
    public int DraftContent { get; set; }
}

public sealed class SystemDashboardRoleVM
{
    public string Role { get; set; } = string.Empty;
    public int Count { get; set; }
    public decimal Percentage { get; set; }
}
