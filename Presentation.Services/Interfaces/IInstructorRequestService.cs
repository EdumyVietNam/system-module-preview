using Presentation.Context.ViewModels;
using Presentation.Context.DTOs.Pagination;
using Presentation.Models;

namespace Presentation.Services.Interfaces
{
    public interface IInstructorRequestService : IEntityServices<InstructorRequest>
    {
        List<InstructorRequestVM> MapToViewModels(IEnumerable<InstructorRequest> requests);
        PagingResponse<InstructorRequestPaginationVM> GetPagination(PagingRequest request);
        InstructorRequestGroupedVM GetAllGroupedByStatus();
        InstructorRequestGroupedVM GetByUserGroupedByStatus(string userId);
    }
}
