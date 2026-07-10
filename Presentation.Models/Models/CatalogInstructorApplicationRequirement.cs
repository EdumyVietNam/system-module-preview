using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Presentation.Model.Interfaces;

namespace Presentation.Models
{
    /// <summary>
    /// Danh mục yêu cầu đăng ký giảng viên, danh sách phẳng, hỗ trợ mặc định
    /// CAT_InstructorApplicationRequirements
    /// </summary>
    [Table("CAT_InstructorApplicationRequirements")]
    public class CatalogInstructorApplicationRequirement : BaseEntity
    {
        /// <summary>
        /// Tên yêu cầu
        /// </summary>
        [Required]
        [Column(TypeName = "varchar(255)")]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Mô tả yêu cầu
        /// </summary>
        [Column(TypeName = "longtext")]
        public string? Description { get; set; }

        /// <summary>
        /// Là yêu cầu mặc định
        /// </summary>
        [Column(TypeName = "tinyint(1)")]
        public bool IsDefault { get; set; } = false;

        /// <summary>
        /// Thứ tự sắp xếp
        /// </summary>
        public int SortOrder { get; set; } = 0;
    }
}
