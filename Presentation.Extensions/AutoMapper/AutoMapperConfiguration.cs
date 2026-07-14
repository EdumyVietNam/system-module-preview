using AutoMapper;
using Presentation.Context.DTOs;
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
            CreateMap<CAT_Province, CatProvinceVM>()
                .ForMember(dest => dest.Children, opt => opt.Ignore())
                .ReverseMap()
                .ForMember(dest => dest.Children, opt => opt.Ignore());
            CreateMap<CAT_Occupation, OccupationCreate>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ReverseMap();
        }
    }
}
