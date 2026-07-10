using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Presentation.Model.Interfaces;

namespace Presentation.Models
{
    /// <summary>
    /// Danh mục loại kỳ thi, cấu trúc cây và hỗ trợ mặc định
    /// CAT_ExamCategories
    /// </summary>
    [Table("CAT_ExamCategories")]
    public class CAT_ExamCategory : BaseEntity
    {
        /// <summary>
        /// Tên danh mục kỳ thi
        /// </summary>
        [Required]
        [Column(TypeName = "varchar(255)")]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Mô tả danh mục kỳ thi
        /// </summary>
        [Column(TypeName = "longtext")]
        public string? Description { get; set; }

        /// <summary>
        /// Là danh mục mặc định
        /// </summary>
        [Column(TypeName = "tinyint(1)")]
        public bool IsDefault { get; set; } = false;

        /// <summary>
        /// Thứ tự sắp xếp
        /// </summary>
        public int SortOrder { get; set; } = 0;

        /// <summary>
        /// FK đến danh mục cha
        /// </summary>
        public int? CAT_ExamCategoryId { get; set; }

        /// <summary>
        /// Danh mục cha
        /// </summary>
        [ForeignKey("CAT_ExamCategoryId")]
        public virtual CAT_ExamCategory? CAT_ExamCategor { get; set; }

        /// <summary>
        /// Danh sách danh mục con
        /// </summary>
        [InverseProperty("CAT_ExamCategor")]
        public virtual ICollection<CAT_ExamCategory> ListCAT_ExamCategory { get; set; }
            = new List<CAT_ExamCategory>();
    }
}
