using Presentation.Models;
using Presentation.Repository.Interfaces;
using Presentation.Services.Interfaces;

namespace Presentation.Services.Services
{
    public class ResourceService : EntityServices<Resource>, IResourceService
    {
        public ResourceService(IResourceRepository repository) : base(repository)
        {
        }
    }
}
