using Microsoft.EntityFrameworkCore;
using Presentation.Common.Constants;
using Presentation.Context.CoreDBModelContext;
using Presentation.Models;
using Presentation.Repository.Interfaces;

namespace Presentation.Repository.Repositories
{
    public class SubjectCategoryRepository : Repository<CAT_SubjectCategory>, ISubjectCategoryRepository
    {
        private readonly ApplicationDbContext _context;

        public SubjectCategoryRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<bool> HasLiveReferencesAsync(int id)
        {
            return await _context.CAT_SubjectCategories.AnyAsync(x => x.ParentId == id && x.Status != GeneralStatus.Deleted)
                || await _context.Courses.AnyAsync(x => x.SubjectCategoryId == id && x.Status != GeneralStatus.Deleted);
        }
    }
}