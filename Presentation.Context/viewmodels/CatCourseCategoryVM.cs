
using Presentation.Common.Constants;

namespace Presentation.Context.ViewModels
{
    public class CatCourseCategoryVM
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsDefault { get; set; }
        public int SortOrder { get; set; }
        
        public GeneralStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }

        public int? ParentId { get; set; }
        public CatCourseCategoryVM? Parent { get; set; }
        public List<CatCourseCategoryVM>? Children { get; set; }
    }
}