using Presentation.Models;
using Presentation.Repository.Interfaces;
using Presentation.Services.Interfaces;

namespace Presentation.Services.Services
{
    public class CourseService : EntityServices<Course>, ICourseService
    {
        private readonly ICourseRepository _repository;

        public CourseService(ICourseRepository repository) : base(repository)
        {
            _repository = repository;
        }
        public Task<List<Course>> GetProposedAsync(int subjectCategoryId, string userId, CancellationToken cancellationToken = default)
        {
            if (subjectCategoryId <= 0 || string.IsNullOrWhiteSpace(userId)) throw new ArgumentException("invalid_request");
            return _repository.GetProposedAsync(subjectCategoryId, userId, cancellationToken);
        }
    }
}