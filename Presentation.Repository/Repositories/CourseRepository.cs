using Microsoft.EntityFrameworkCore;
using Presentation.Common.Constants;
using Presentation.Context.CoreDBModelContext;
using Presentation.Models;
using Presentation.Repository.Interfaces;

namespace Presentation.Repository.Repositories
{
    public class CourseRepository : Repository<Course>, ICourseRepository
    {
        public CourseRepository(ApplicationDbContext context) : base(context)
        {
        }

        public Task<Course?> GetActiveWithCreatorAsync(int courseId, CancellationToken cancellationToken)
            => AsQueryable()
                .AsNoTracking()
                .Include(x => x.Creator)
                .FirstOrDefaultAsync(
                    x => x.Id == courseId && x.Status == GeneralStatus.Active,
                    cancellationToken);
    }
}
