using Presentation.Common.Constants;

namespace Presentation.Context.ViewModels
{
    public class CourseVM
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public decimal? PromotionPrice { get; set; }
        public string? ThumbnailUrl { get; set; }
        public int CourseTypeId { get; set; }
        public string CreatorId { get; set; } = string.Empty;
        public int? TagId { get; set; }
        public int? SubjectCategoryId { get; set; }
        public GeneralStatus Status { get; set; }
        public BusinessStatus BusinessStatus { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public DateTime? SubmittedAt { get; set; }
        public DateTime? ReviewedAt { get; set; }
        public string? ReviewedBy { get; set; }
        public string? ReviewNote { get; set; }

        // Yêu cầu: Số lượng Exam
        public int TotalExams { get; set; }

        // Yêu cầu: Thông tin lesson + tài nguyên (thông qua Section)
        public List<CourseSectionVM> Sections { get; set; } = new List<CourseSectionVM>();
    }

    public class CourseSectionVM
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int CourseId { get; set; }
        public List<LessonVM> Lessons { get; set; } = new List<LessonVM>();
    }

    public class LessonVM
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int SectionId { get; set; }
        public List<ResourceVM> Resources { get; set; } = new List<ResourceVM>();
    }

    public class ResourceVM
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
        public int LessonId { get; set; }
    }
}
