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
    public class CatalogSubjectCategory : BaseEntity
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
        public int? CatalogSubjectCategoryId { get; set; }

        /// <summary>
        /// Danh mục cha
        /// </summary>
        [ForeignKey("CatalogSubjectCategoryId")]
        public virtual CatalogSubjectCategory? CatalogSubjectCategor { get; set; }

        /// <summary>
        /// Danh sách danh mục con
        /// </summary>
        [InverseProperty("CatalogSubjectCategor")]
        public virtual ICollection<CatalogSubjectCategory> ListCatalogSubjectCategory { get; set; }
            = new List<CatalogSubjectCategory>();
    }
}
