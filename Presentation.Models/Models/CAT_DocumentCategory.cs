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
        public int? ParentId { get; set; }

        /// <summary>
        /// Danh mục cha
        /// </summary>
        [ForeignKey(nameof(ParentId))]
        public virtual CAT_DocumentCategory? Parent { get; set; }

        /// <summary>
        /// Danh sách danh mục con
        /// </summary>
        [InverseProperty(nameof(Parent))]
        public virtual ICollection<CAT_DocumentCategory> Children { get; set; }
            = new List<CAT_DocumentCategory>();
    }
}
