using Microsoft.EntityFrameworkCore;
using Presentation.Common.Constants;
using Presentation.Context.CoreDBModelContext;
using Presentation.Models;
using Presentation.Repository.Interfaces;

namespace Presentation.Repository.Repositories;

public class EnrollmentRepository : Repository<Enrollment>, IEnrollmentRepository
{
    private readonly ApplicationDbContext _context;

    public EnrollmentRepository(ApplicationDbContext context) : base(context)
    {
        _context = context;
    }

    public Task<bool> HasActiveAsync(string userId, int courseId, CancellationToken cancellationToken)
        => _context.Enrollments.AsNoTracking().AnyAsync(
            x => x.UserId == userId
                && x.CourseId == courseId
                && x.Status == GeneralStatus.Active,
            cancellationToken);
}
