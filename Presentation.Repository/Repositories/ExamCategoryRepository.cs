using Microsoft.EntityFrameworkCore;
using Presentation.Common.Constants;
using Presentation.Context.CoreDBModelContext;
using Presentation.Models;
using Presentation.Repository.Interfaces;

namespace Presentation.Repository.Repositories
{
    public class ExamCategoryRepository : Repository<CAT_ExamCategory>, IExamCategoryRepository
    {
        private readonly ApplicationDbContext _context;

        public ExamCategoryRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<bool> HasLiveReferencesAsync(int id)
        {
            return await _context.CAT_ExamCategories.AnyAsync(x => x.ParentId == id && x.Status != GeneralStatus.Deleted)
                || await _context.Exams.AnyAsync(x => x.ExamCategoryId == id && x.Status != GeneralStatus.Deleted);
        }
    }
}