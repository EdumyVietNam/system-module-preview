using AutoMapper;
using Presentation.Context.DTOs;
using Presentation.Context.DTOs.Profile;
using Presentation.Context.DTOs.SubjectCategory;
using Presentation.Context.DTOs.Tag;
using Presentation.Context.DTOs.NotificationType;
using Presentation.Context.DTOs.VoucherType;
using Presentation.Context.DTOs.GradingRule;
using Presentation.Context.DTOs.InstructorApplicationRequirement;
using Presentation.Context.DTOs.CourseType;
using Presentation.Context.DTOs.Level;
using Presentation.Context.DTOs.DocumentType;
using Presentation.Context.DTOs.ExamCategory;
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
            CreateMap<CAT_Occupation, CatOccupationVM>()
                .ForMember(dest => dest.Children, opt => opt.Ignore())
                .ForMember(dest => dest.Parent, opt => opt.Ignore())
                .ReverseMap()
                .ForMember(dest => dest.Children, opt => opt.Ignore())
                .ForMember(dest => dest.Parent, opt => opt.Ignore());
            CreateMap<CAT_Province, CatProvinceVM>()
                .ForMember(dest => dest.Children, opt => opt.Ignore())
                .ForMember(dest => dest.Parent, opt => opt.Ignore())
                .ReverseMap()
                .ForMember(dest => dest.Children, opt => opt.Ignore())
                .ForMember(dest => dest.Parent, opt => opt.Ignore());
            CreateMap<CAT_Occupation, OccupationCreate>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ReverseMap();

            CreateMap<CAT_SubjectCategory, CatSubjectCategoryVM>()
                .ForMember(dest => dest.Children, opt => opt.Ignore())
                .ForMember(dest => dest.Parent, opt => opt.Ignore())
                .ReverseMap()
                .ForMember(dest => dest.Children, opt => opt.Ignore())
                .ForMember(dest => dest.Parent, opt => opt.Ignore());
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
            CreateMap<Voucher, VoucherVM>();
            CreateMap<VoucherGrantRules, VoucherGrantRulesVM>();

            CreateMap<CAT_NotificationType, CatNotificationTypeVM>().ReverseMap();
            CreateMap<CAT_NotificationType, NotificationTypeCreate>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ReverseMap();

            CreateMap<UserNotification, UserNotificationVM>()
                .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.Notification != null ? src.Notification.Title : string.Empty))
                .ForMember(dest => dest.Content, opt => opt.MapFrom(src => src.Notification != null ? src.Notification.Content : string.Empty))
                .ForMember(dest => dest.TemplateData, opt => opt.MapFrom(src => src.Notification != null ? src.Notification.TemplateData : null))
                .ForMember(dest => dest.ActionUrl, opt => opt.MapFrom(src => src.Notification != null ? src.Notification.ActionUrl : null))
                .ForMember(dest => dest.EntityType, opt => opt.MapFrom(src => src.Notification != null ? src.Notification.EntityType : null))
                .ForMember(dest => dest.EntityId, opt => opt.MapFrom(src => src.Notification != null ? src.Notification.EntityId : null))
                .ForMember(dest => dest.TypeCode, opt => opt.MapFrom(src => src.Notification != null && src.Notification.NotificationType != null ? src.Notification.NotificationType.Code : string.Empty))
                .ForMember(dest => dest.TypeName, opt => opt.MapFrom(src => src.Notification != null && src.Notification.NotificationType != null ? src.Notification.NotificationType.Name : string.Empty))
                .ForMember(dest => dest.Icon, opt => opt.MapFrom(src => src.Notification != null && src.Notification.NotificationType != null ? src.Notification.NotificationType.Icon : null))
                .ForMember(dest => dest.Color, opt => opt.MapFrom(src => src.Notification != null && src.Notification.NotificationType != null ? src.Notification.NotificationType.Color : null));

            CreateMap<CAT_GradingRule, CatGradingRuleVM>().ReverseMap();
            CreateMap<CAT_GradingRule, GradingRuleCreate>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ReverseMap();

            CreateMap<CAT_InstructorApplicationRequirement, CatInstructorApplicationRequirementVM>().ReverseMap();
            CreateMap<CAT_InstructorApplicationRequirement, InstructorApplicationRequirementCreate>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ReverseMap();

            CreateMap<ProfileUpdateReq, ApplicationUser>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.UserName, opt => opt.Ignore())
                .ForMember(dest => dest.AvatarUrl, opt => opt.Ignore())
                .ForMember(dest => dest.NormalizedUserName, opt => opt.Ignore())
                .ForMember(dest => dest.Email, opt => opt.Ignore())
                .ForMember(dest => dest.NormalizedEmail, opt => opt.Ignore())
                .ForMember(dest => dest.EmailConfirmed, opt => opt.Ignore())
                .ForMember(dest => dest.PasswordHash, opt => opt.Ignore())
                .ForMember(dest => dest.SecurityStamp, opt => opt.Ignore())
                .ForMember(dest => dest.ConcurrencyStamp, opt => opt.Ignore())
                .ForMember(dest => dest.PhoneNumber, opt => opt.Ignore())
                .ForMember(dest => dest.PhoneNumberConfirmed, opt => opt.Ignore())
                .ForMember(dest => dest.TwoFactorEnabled, opt => opt.Ignore())
                .ForMember(dest => dest.LockoutEnd, opt => opt.Ignore())
                .ForMember(dest => dest.LockoutEnabled, opt => opt.Ignore())
                .ForMember(dest => dest.AccessFailedCount, opt => opt.Ignore())
                .ForMember(dest => dest.GoogleId, opt => opt.Ignore())
                .ForMember(dest => dest.LastLoginAt, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.Status, opt => opt.Ignore())
                .ForMember(dest => dest.ListUserActionToken, opt => opt.Ignore())
                .ForMember(dest => dest.Province, opt => opt.Ignore())
                .ForMember(dest => dest.Occupation, opt => opt.Ignore())
                .ForMember(dest => dest.Level, opt => opt.Ignore());

            CreateMap<ApplicationUser, ProfileVM>();
            CreateMap<UserDocument, UserDocumentVM>()
                .ForMember(dest => dest.ApplicationTypeName, opt => opt.MapFrom(src => src.ApplicationType != null ? src.ApplicationType.Name : null))
                .ForMember(dest => dest.FileViewUrl, opt => opt.Ignore())
                .ReverseMap()
                .ForMember(dest => dest.User, opt => opt.Ignore())
                .ForMember(dest => dest.ApplicationType, opt => opt.Ignore());
            CreateMap<Course, CourseVM>().ReverseMap();
            CreateMap<CourseEssayAssignment, CourseEssayAssignmentVM>();
            CreateMap<CourseEssaySubmission, CourseEssaySubmissionVM>()
                .ForMember(d => d.StudentName, o => o.MapFrom(s => s.Student != null ? s.Student.FullName : null))
                .ForMember(d => d.StudentEmail, o => o.MapFrom(s => s.Student != null ? s.Student.Email : null))
                .ForMember(d => d.AssignmentName, o => o.MapFrom(s => s.Assignment != null ? s.Assignment.Name : null));
            CreateMap<Course, EnrollmentCourseVM>()
                .ForMember(dest => dest.CourseId, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.TotalExams, opt => opt.Ignore())
                .ForMember(dest => dest.EnrolledAt, opt => opt.Ignore())
                .ForMember(dest => dest.Status, opt => opt.Ignore());
            CreateMap<CourseSection, CourseSectionVM>().ReverseMap();
            CreateMap<Lesson, LessonVM>().ReverseMap();
            CreateMap<Resource, ResourceVM>().ReverseMap();
            CreateMap<Exam, ExamVM>()
            .ForMember(dest => dest.TotalQuestions, opt => opt.Ignore())
            .ForMember(dest => dest.CourseName, opt => opt.Ignore())
            .ForMember(dest => dest.Course, opt => opt.Ignore())
            .ReverseMap();
            CreateMap<Exam, EnrollmentExamVM>()
                .ForMember(dest => dest.ExamId, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.TotalQuestions, opt => opt.Ignore())
                .ForMember(dest => dest.EnrolledAt, opt => opt.Ignore())
                .ForMember(dest => dest.Status, opt => opt.Ignore());

            // CourseType
            CreateMap<CAT_CourseType, CatCourseTypeVM>().ReverseMap()
                .ForMember(dest => dest.Courses, opt => opt.Ignore());
            CreateMap<CAT_CourseType, CourseTypeCreate>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ReverseMap()
                .ForMember(dest => dest.Courses, opt => opt.Ignore());

            // Level
            CreateMap<CAT_Level, CatLevelVM>();
            CreateMap<CatLevelVM, CAT_Level>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedBy, opt => opt.Ignore());
            CreateMap<LevelCreate, CAT_Level>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedBy, opt => opt.Ignore());

            // DocumentType
            CreateMap<CAT_DocumentType, CatDocumentTypeVM>().ReverseMap()
                .ForMember(dest => dest.Resources, opt => opt.Ignore());
            CreateMap<CAT_DocumentType, DocumentTypeCreate>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ReverseMap()
                .ForMember(dest => dest.Resources, opt => opt.Ignore());

            // ExamCategory
            CreateMap<CAT_ExamCategory, CatExamCategoryVM>()
                .ForMember(dest => dest.Children, opt => opt.Ignore())
                .ForMember(dest => dest.Parent, opt => opt.Ignore())
                .ReverseMap()
                .ForMember(dest => dest.Children, opt => opt.Ignore())
                .ForMember(dest => dest.Parent, opt => opt.Ignore())
                .ForMember(dest => dest.Exams, opt => opt.Ignore());
            CreateMap<CAT_ExamCategory, ExamCategoryCreate>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ReverseMap()
                .ForMember(dest => dest.Children, opt => opt.Ignore())
                .ForMember(dest => dest.Parent, opt => opt.Ignore())
                .ForMember(dest => dest.Exams, opt => opt.Ignore());
        }
    }
}
