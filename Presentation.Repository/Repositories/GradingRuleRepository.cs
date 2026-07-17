using Presentation.Context.CoreDBModelContext;
using Presentation.Models;
using Presentation.Repository.Interfaces;

namespace Presentation.Repository.Repositories
{
    public class GradingRuleRepository : Repository<CAT_GradingRule>, IGradingRuleRepository
    {
        public GradingRuleRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}