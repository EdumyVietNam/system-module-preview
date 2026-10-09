using System.ComponentModel.DataAnnotations.Schema;
using Presentation.Model.Interfaces;

namespace Presentation.Models
{
    /// <summary>
    /// Danh mục loại kỳ thi, cấu trúc cây tối đa 2 cấp và hỗ trợ mặc định
    /// CAT_ExamCategories
    /// </summary>
    [Table("CAT_ExamCategories")]
    public class CAT_ExamCategory : BaseEntity
    {
        /// <summary>
        /// FK đến danh mục cha (null nếu là mục gốc)
        /// </summary>
        public int? ParentId { get; set; }

        /// <summary>
        /// Danh mục cha
        /// </summary>
        [ForeignKey(nameof(ParentId))]
        public virtual CAT_ExamCategory? Parent { get; set; }

        /// <summary>
        /// Danh sách danh mục con
        /// </summary>
        [InverseProperty(nameof(Parent))]
        public virtual ICollection<CAT_ExamCategory> Children { get; set; }
            = new List<CAT_ExamCategory>();

        /// <summary>
        /// Danh sách đề thi thuộc danh mục này
        /// </summary>
        [InverseProperty(nameof(Exam.ExamCategory))]
        public virtual ICollection<Exam> Exams { get; set; } = new List<Exam>();
    }
}
