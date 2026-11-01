using Presentation.Context.DTOs.Pagination;
using Presentation.Context.DTOs.Report;
using Presentation.Context.ViewModels;

namespace Presentation.Services.Interfaces;

public enum ReportCreateFailure { None, TargetNotFound, AccessDenied }
public enum ReportResolveFailure { None, NotFound, AlreadyResolved }

public interface IReportService
{
    Task<(ReportVM? Report, ReportCreateFailure Failure)> CreateAsync(
        string userId, CreateReportRequest request, CancellationToken cancellationToken);
    Task<PagingResponse<ReportVM>> GetMyPageAsync(
        string userId, MyReportPagingRequest request, CancellationToken cancellationToken);
    Task<PagingResponse<ReportVM>> GetAdminPageAsync(
        ReportPagingRequest request, CancellationToken cancellationToken);
    Task<ReportVM?> GetByIdAsync(
        int id, string userId, bool isAdmin, CancellationToken cancellationToken);
    Task<(ReportVM? Report, ReportResolveFailure Failure)> ResolveAsync(
        int id, string adminId, string note, CancellationToken cancellationToken);
}
