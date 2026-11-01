using Microsoft.EntityFrameworkCore;
using Presentation.Common.Constants;
using Presentation.Context.CoreDBModelContext;
using Presentation.Models;
using Presentation.Repository.Interfaces;

namespace Presentation.Repository.Repositories
{
    public class CourseRepository : Repository<Course>, ICourseRepository
    {
        private readonly ApplicationDbContext _context;

        public CourseRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        /// <summary>Chọn tối đa 7 khóa đã xuất bản trong cùng nhóm danh mục gốc.</summary>
        public async Task<List<Course>> GetProposedAsync(int subjectCategoryId, string userId,
            CancellationToken cancellationToken = default)
        {
            var category = await _context.CAT_SubjectCategories.AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == subjectCategoryId && x.Status == GeneralStatus.Active, cancellationToken);
            if (category == null) throw new KeyNotFoundException("subject_category_not_found");
            var rootId = category.ParentId ?? category.Id;
            var root = category.ParentId.HasValue
                ? await _context.CAT_SubjectCategories.AsNoTracking().FirstOrDefaultAsync(
                    x => x.Id == rootId && x.Status == GeneralStatus.Active, cancellationToken)
                : category;
            if (root == null) throw new KeyNotFoundException("subject_category_not_found");
            if (root.ParentId.HasValue) throw new ArgumentException("subject_category_parent_invalid");
            var categoryIds = _context.CAT_SubjectCategories.Where(x => x.Status == GeneralStatus.Active
                && (x.Id == rootId || x.ParentId == rootId)).Select(x => x.Id);
            return await AsQueryable().AsNoTracking().Where(x => x.Status == GeneralStatus.Active
                && x.BusinessStatus == BusinessStatus.Published && x.SubjectCategoryId.HasValue
                && categoryIds.Contains(x.SubjectCategoryId.Value)
                && !_context.Enrollments.Any(e => e.CourseId == x.Id && e.UserId == userId
                    && (e.Status == GeneralStatus.Active || e.Status == GeneralStatus.InActive)))
                .OrderBy(x => EF.Functions.Random()).Take(7).ToListAsync(cancellationToken);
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
