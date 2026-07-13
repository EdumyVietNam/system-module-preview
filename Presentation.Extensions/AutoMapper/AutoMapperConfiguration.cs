using AutoMapper;
using Presentation.Context.ViewModels;
using Presentation.Models;

namespace Presentation.Extensions.AutoMapper
{
    public class AutoMapperConfiguration : Profile
    {
        public AutoMapperConfiguration()
        : this("MyProfile")
        {
        }

        protected AutoMapperConfiguration(string profileName)
        : base(profileName)
        {
            CreateMap<CAT_Occupation, CatOccupationVM>().ReverseMap();
        }
    }
}
