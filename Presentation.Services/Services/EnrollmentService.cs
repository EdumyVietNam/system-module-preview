using Microsoft.EntityFrameworkCore;
using Presentation.Common.Constants;
using Presentation.Context.CoreDBModelContext;
using Presentation.Models;
using Presentation.Services.Interfaces;

namespace Presentation.Services.Implements
{
    public class EnrollmentService : IEnrollmentService
    {
        private readonly ApplicationDbContext _context;

        public EnrollmentService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> HasActiveStudentsAsync(int courseId)
        {
            return await _context.Set<Enrollment>()
                .AnyAsync(e => e.CourseId == courseId && e.Status == GeneralStatus.Active);
        }
    }
}