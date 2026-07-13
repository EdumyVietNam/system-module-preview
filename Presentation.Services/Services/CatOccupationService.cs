using Presentation.Models;
using Presentation.Repository.Interfaces;
using Presentation.Services.interfaces;

namespace Presentation.Services
{
    public class CatOccupationService : EntityServices<CAT_Occupation>, ICatOccupationService
    {
        public CatOccupationService(IOccupationRepository occupationRepository) : base(occupationRepository)
        {

        }
    }
}