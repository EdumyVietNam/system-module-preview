using Presentation.Context.ViewModels;
using Presentation.Models;

namespace Presentation.Services.Interfaces
{
    public interface IInstructorRequestService : IEntityServices<InstructorRequest>
    {
        List<InstructorRequestVM> MapToViewModels(IEnumerable<InstructorRequest> requests);
        InstructorRequestGroupedVM GetAllGroupedByStatus();
        InstructorRequestGroupedVM GetByUserGroupedByStatus(string userId);
    }
}
