using Presentation.Models;
using Presentation.Repository.Interfaces;
using Presentation.Services.Interfaces;

namespace Presentation.Services.Services
{
    public class CatVoucherTypeService : EntityServices<CAT_VoucherType>, ICatVoucherTypeService
    {
        public CatVoucherTypeService(IVoucherTypeRepository repository) : base(repository)
        {
        }
    }
}