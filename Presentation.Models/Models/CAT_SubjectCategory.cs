using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Presentation.Model.Interfaces;

namespace Presentation.Models
{
    /// <summary>
    /// Danh mục loại môn học, cấu trúc cây (tối đa 3 cấp)
    /// CAT_SubjectCategories
    /// </summary>
    [Table("CAT_SubjectCategories")]
    public class CAT_SubjectCategory : BaseEntity
    {
        /// <summary>
        /// Tên danh mục môn học
        /// </summary>
        [Required]
        [Column(TypeName = "varchar(255)")]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Mô tả danh mục môn học
        /// </summary>
        [Column(TypeName = "longtext")]
        public string? Description { get; set; }

        /// <summary>
        /// Là danh mục mặc định (chỉ 1 bản ghi được set mặc định)
        /// </summary>
        [Column(TypeName = "tinyint(1)")]
        public bool IsDefault { get; set; } = false;

        /// <summary>
        /// Thứ tự sắp xếp
        /// </summary>
        public int SortOrder { get; set; } = 0;

        /// <summary>
        /// FK đến danh mục cha (null nếu là cấp 1)
        /// </summary>
        public int? CAT_SubjectCategoryId { get; set; }

        /// <summary>
        /// Danh mục cha
        /// </summary>
        [ForeignKey("CAT_SubjectCategoryId")]
        public virtual CAT_SubjectCategory? CAT_SubjectCategor { get; set; }

        /// <summary>
        /// Danh sách danh mục con
        /// </summary>
        [InverseProperty("CAT_SubjectCategor")]
        public virtual ICollection<CAT_SubjectCategory> ListCAT_SubjectCategory { get; set; }
            = new List<CAT_SubjectCategory>();
    }
}
