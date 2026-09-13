using Microsoft.EntityFrameworkCore;
using Presentation.Common.Constants;
using Presentation.Context.CoreDBModelContext;
using Presentation.Models;
using Presentation.Repository.Interfaces;

namespace Presentation.Repository.Repositories;

public class ApplicationUserRepository : Repository<ApplicationUser>, IApplicationUserRepository
{
    private readonly ApplicationDbContext _context;

    public ApplicationUserRepository(ApplicationDbContext context) : base(context)
    {
        _context = context;
    }

    public Task<ApplicationUser?> GetActiveAsync(string userId, CancellationToken cancellationToken)
        => _context.Users.AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.Id == userId && x.Status == GeneralStatus.Active,
                cancellationToken);
}
