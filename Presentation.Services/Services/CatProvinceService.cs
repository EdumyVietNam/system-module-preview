using Presentation.Models;
using Presentation.Repository.Interfaces;
using Presentation.Services.interfaces;

namespace Presentation.Services
{
    public class ProvinceService : EntityServices<CAT_Province>, IProvinceService
    {
        public ProvinceService(IProvinceRepository repository) : base(repository)
        {

        }
    }
}