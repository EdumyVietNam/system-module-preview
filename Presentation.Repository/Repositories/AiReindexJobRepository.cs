using Presentation.Context.CoreDBModelContext;
using Presentation.Models;
using Presentation.Repository.Interfaces;

namespace Presentation.Repository.Repositories;

public class AiReindexJobRepository : Repository<AiReindexJob>, IAiReindexJobRepository
{
    public AiReindexJobRepository(ApplicationDbContext context) : base(context)
    {
    }
}
