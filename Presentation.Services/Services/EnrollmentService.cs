using Presentation.Common.Constants;
using Presentation.Models;
using Presentation.Repository;
using Presentation.Services.Interfaces;

namespace Presentation.Services.Services
{
    public class EnrollmentService : EntityServices<Enrollment>, IEnrollmentService
    {
        public EnrollmentService(IRepository<Enrollment> repository) : base(repository)
        {
        }

        public async Task<bool> HasActiveStudentsAsync(int courseId)
        {
            var hasStudents = GetMany(e => e.CourseId == courseId && e.Status == GeneralStatus.Active).Any();

            return await Task.FromResult(hasStudents);
        }
    }
}