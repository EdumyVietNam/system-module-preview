# Mapping Standards

## [!] AutoMapper Profile

Sử dụng một Profile duy nhất: `AutoMapperConfiguration`:

```csharp
namespace Presentation.Extensions.AutoMapper
{
    public class AutoMapperConfiguration : Profile
    {
        public AutoMapperConfiguration() : this("MyProfile") { }

        protected AutoMapperConfiguration(string profileName) : base(profileName)
        {
            // Entity → VM
            CreateMap<ACC_TrainingPlan, AccTrainingPlanViewVM>()
                .ForMember(dest => dest.CurriculumFrameworks,
                    opt => opt.MapFrom<TrainingPlanCurriculumFrameworkResolver>());

            // VM → Entity (for create)
            CreateMap<AccTrainingPlanCreate, ACC_TrainingPlan>()
                .ForMember(dest => dest.Id, opt => opt.Ignore());

            // Bidirectional
            CreateMap<CAT_CourseType, CourseTypeVM>().ReverseMap();
        }
    }
}
```

## [!] Registration

```csharp
// Program.cs
builder.Services.AddAutoMapper(cfg => cfg.AddProfile<AutoMapperConfiguration>());
```

## [!] Mapping Convention Rules

| Scenario | Rule | Ví dụ |
|----------|------|-------|
| Entity → VM | `CreateMap<Entity, VM>()` | `ACC_TrainingPlan → AccTrainingPlanViewVM` |
| VM → Entity | `CreateMap<Entity, VM>().ReverseMap()` | `CAT_CourseType → CourseTypeVM` |
| Create VM → Entity | `CreateMap<CreateVM, Entity>().ForMember(dest => dest.Id, opt => opt.Ignore())` | Bỏ qua Id |
| Entity → View VM | `CreateMap<Entity, ViewVM>()` | Với `ForMember` cho navigation |
| Bidirectional | `.ReverseMap()` | Khi cả 2 chiều |
| Custom resolver | `opt => opt.MapFrom<{Name}Resolver>()` | Khi cần logic phức tạp |

## [!] ForMember — Ignore Id

```csharp
// [!] Khi map từ CreateVM sang Entity, luôn ignore Id
CreateMap<AccTrainingPlanCreate, ACC_TrainingPlan>()
    .ForMember(dest => dest.Id, opt => opt.Ignore());
```

## [!] ForMember — Map Navigation

```csharp
CreateMap<CUR_CurriculumFramework, CurriculumFrameworkVM>()
    .ForMember(dest => dest.EducationSystem, opt => opt.MapFrom(src => src.EducationSystem))
    .ForMember(dest => dest.Major, opt => opt.MapFrom(src => src.Major))
    .ForMember(dest => dest.Profession, opt => opt.MapFrom(src => src.Profession));
```

## [!] Custom IValueResolver

```csharp
namespace Presentation.Extensions.AutoMapper.Resolvers
{
    public class TrainingPlanCurriculumFrameworkResolver
        : IValueResolver<ACC_TrainingPlan, AccTrainingPlanViewVM, List<CurriculumFrameworkInTrainingPlanVM>>
    {
        public List<CurriculumFrameworkInTrainingPlanVM> Resolve(
            ACC_TrainingPlan src,
            AccTrainingPlanViewVM dest,
            List<CurriculumFrameworkInTrainingPlanVM> destMember,
            ResolutionContext context)
        {
            // Complex mapping logic...
            return frameworks;
        }
    }
}
```

## [!] Mapping for JSON Fields

```csharp
// Khi entity có JSON string field cần serialize/deserialize
CreateMap<ACC_CoursePricing, CoursePricingVM>()
    .ForMember(dest => dest.ListCourseTypeItem,
        opt => opt.MapFrom(src =>
            JsonConvert.DeserializeObject<List<CourseTypeItemViewVM>>(src.JsonData)));

CreateMap<CoursePricingCreateVM, ACC_CoursePricing>()
    .ForMember(dest => dest.JsonData,
        opt => opt.MapFrom(src =>
            JsonConvert.SerializeObject(src.ListCourseTypeItem)));
```

## [!] Mapping Summary

- Tất cả mapping definitions tập trung trong một Profile
- Resolver được tách riêng trong `Resolvers/` folder
- Khi thêm entity mới, thêm mapping trong `AutoMapperConfiguration`
- `.ReverseMap()` dùng khi cần map 2 chiều
- `.ForMember(dest => dest.Id, opt => opt.Ignore())` cho create VMs
