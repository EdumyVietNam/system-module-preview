namespace Presentation.Context.DTOs.SubjectCategory
{
    public class SubjectCategoryCreate : BaseCreateModel
    {
        public int? ParentId { get; set; }
        public bool IsDefault { get; set; }
        public int SortOrder { get; set; }
    }
}