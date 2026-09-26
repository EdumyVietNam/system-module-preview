using Presentation.Common.Constants;
using Presentation.Context.ViewModels;

namespace Presentation.Context.ViewModels
{
    public class ExamVM
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int DurationMinutes { get; set; }
        public int QuestionsPerAttempt { get; set; }
        public decimal MaxScore => 10m;
        public decimal? PassingScore { get; set; }

        public GeneralStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        
        public int TotalQuestions { get; set; }

        public int? CourseId { get; set; }
        public string? CourseName { get; set; }

        public CourseVM? Course { get; set; }

        public int? ExamCategoryId { get; set; }
        public string? ExamCategoryName { get; set; }
    }
}
