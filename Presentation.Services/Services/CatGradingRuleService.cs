using Presentation.Models;
using Presentation.Repository.Interfaces;
using Presentation.Services.Interfaces;

namespace Presentation.Services.Services
{
    public class CatGradingRuleService : EntityServices<CAT_GradingRule>, ICatGradingRuleService
    {
        public CatGradingRuleService(IGradingRuleRepository repository) : base(repository)
        {
        }
    }
}