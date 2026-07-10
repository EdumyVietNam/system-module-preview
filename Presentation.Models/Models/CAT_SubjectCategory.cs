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
        /// FK đến danh mục cha (null nếu là cấp 1)
        /// </summary>
        public int? CAT_SubjectCategoryId { get; set; }

        /// <summary>
        /// Danh mục cha
        /// </summary>
        [ForeignKey(nameof(CAT_SubjectCategoryId))]
        public virtual CAT_SubjectCategory? SubjectCategory { get; set; }

        /// <summary>
        /// Danh sách danh mục con
        /// </summary>
        [InverseProperty(nameof(SubjectCategory))]
        public virtual ICollection<CAT_SubjectCategory> ListSubjectCategory { get; set; }
            = new List<CAT_SubjectCategory>();
    }
}
