using Presentation.Models;
using Presentation.Repository.Interfaces;
using Presentation.Services.Interfaces;

namespace Presentation.Services.Services
{
    public class CatTagService : EntityServices<CAT_Tag>, ICatTagService
    {
        public CatTagService(ITagRepository repository) : base(repository)
        {
        }
    }
}