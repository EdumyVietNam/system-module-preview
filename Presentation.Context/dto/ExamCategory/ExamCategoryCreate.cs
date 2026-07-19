namespace Presentation.Context.DTOs.ExamCategory
{
    public class ExamCategoryCreate : BaseCreateModel
    {
        public int? ParentId { get; set; }
        public bool IsDefault { get; set; }
        public int SortOrder { get; set; }
    }
}