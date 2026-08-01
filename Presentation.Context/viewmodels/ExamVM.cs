using Presentation.Common.Constants;
using Presentation.Context.ViewModels;

namespace Presentation.Context.ViewModels
{
    public class ExamVM
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int DurationMinutes { get; set; }
        public decimal TotalPoints { get; set; }
        public decimal? PassingScore { get; set; }
        public bool ShuffleQuestions { get; set; }
        public bool ShuffleOptions { get; set; }
        public int MaxAttempts { get; set; }
        public bool ShowResult { get; set; }
        
        public GeneralStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        
        public int TotalQuestions { get; set; }

        public int? CourseId { get; set; }
        public string? CourseName { get; set; }
        
        public CourseVM? Course { get; set; }
    }
}