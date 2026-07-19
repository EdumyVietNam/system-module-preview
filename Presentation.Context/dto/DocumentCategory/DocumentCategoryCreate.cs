namespace Presentation.Context.DTOs.DocumentCategory
{
    public class DocumentCategoryCreate : BaseCreateModel
    {
        public int? ParentId { get; set; }
        public bool IsDefault { get; set; }
        public int SortOrder { get; set; }
    }
}