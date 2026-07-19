namespace Presentation.Context.DTOs.CourseCategory
{
    public class CourseCategoryCreate : BaseCreateModel
    {
        public int? ParentId { get; set; }
        public bool IsDefault { get; set; }
        public int SortOrder { get; set; }
    }
}