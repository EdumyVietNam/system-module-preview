using System.ComponentModel.DataAnnotations.Schema;
using Presentation.Model.Interfaces;

namespace Presentation.Models
{
    /// <summary>
    /// Danh mục loại tài liệu, cấu trúc cây và hỗ trợ mặc định
    /// CAT_DocumentCategories
    /// </summary>
    [Table("CAT_DocumentCategories")]
    public class CAT_DocumentCategory : BaseEntity
    {
        /// <summary>
        /// FK đến danh mục cha
        /// </summary>
        public int? CAT_DocumentCategoryId { get; set; }

        /// <summary>
        /// Danh mục cha
        /// </summary>
        [ForeignKey(nameof(CAT_DocumentCategoryId))]
        public virtual CAT_DocumentCategory? DocumentCategory { get; set; }

        /// <summary>
        /// Danh sách danh mục con
        /// </summary>
        [InverseProperty(nameof(DocumentCategory))]
        public virtual ICollection<CAT_DocumentCategory> ListDocumentCategory { get; set; }
            = new List<CAT_DocumentCategory>();
    }
}
