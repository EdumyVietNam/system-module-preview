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
        /// FK đến danh mục cha
        /// </summary>
        public int? CAT_ExamCategoryId { get; set; }

        /// <summary>
        /// Danh mục cha
        /// </summary>
        [ForeignKey(nameof(CAT_ExamCategoryId))]
        public virtual CAT_ExamCategory? ExamCategory { get; set; }

        /// <summary>
        /// Danh sách danh mục con
        /// </summary>
        [InverseProperty(nameof(ExamCategory))]
        public virtual ICollection<CAT_ExamCategory> ListExamCategory { get; set; }
            = new List<CAT_ExamCategory>();
    }
}
