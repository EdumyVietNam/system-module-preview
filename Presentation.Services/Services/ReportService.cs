using Presentation.Models;
using Presentation.Repository.Interfaces;
using Presentation.Services.Interfaces;

namespace Presentation.Services.Services
{
    public class ReportService : EntityServices<Report>, IReportService
    {
        public ReportService(IReportRepository repository) : base(repository)
        {
        }
    }
}
