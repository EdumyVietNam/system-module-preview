using Presentation.Context.CoreDBModelContext;
using Presentation.Models;
using Presentation.Repository.Interfaces;

namespace Presentation.Repository.Repositories;

public class AiCourseIndexRepository : Repository<AiCourseIndex>, IAiCourseIndexRepository
{
    public AiCourseIndexRepository(ApplicationDbContext context) : base(context)
    {
    }
}
