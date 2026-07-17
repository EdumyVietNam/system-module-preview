using AutoMapper;
using Presentation.Context.DTOs;
using Presentation.Context.DTOs.SubjectCategory;
using Presentation.Context.DTOs.Tag;
using Presentation.Context.DTOs.VoucherType;
using Presentation.Context.DTOs.GradingRule;
using Presentation.Context.DTOs.InstructorApplicationRequirement;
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

            CreateMap<CAT_SubjectCategory, CatSubjectCategoryVM>().ReverseMap();
            CreateMap<CAT_SubjectCategory, SubjectCategoryCreate>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ReverseMap();

            CreateMap<CAT_Tag, CatTagVM>().ReverseMap();
            CreateMap<CAT_Tag, TagCreate>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ReverseMap();

            CreateMap<CAT_VoucherType, CatVoucherTypeVM>().ReverseMap();
            CreateMap<CAT_VoucherType, VoucherTypeCreate>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ReverseMap();

            CreateMap<CAT_GradingRule, CatGradingRuleVM>().ReverseMap();
            CreateMap<CAT_GradingRule, GradingRuleCreate>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ReverseMap();

            CreateMap<CAT_InstructorApplicationRequirement, CatInstructorApplicationRequirementVM>().ReverseMap();
            CreateMap<CAT_InstructorApplicationRequirement, InstructorApplicationRequirementCreate>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ReverseMap();
        }
    }
}
