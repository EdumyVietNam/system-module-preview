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
        public int? ParentId { get; set; }

        /// <summary>
        /// Danh mục cha
        /// </summary>
        [ForeignKey(nameof(ParentId))]
        public virtual CAT_SubjectCategory? Parent { get; set; }

        /// <summary>
        /// Danh sách danh mục con
        /// </summary>
        [InverseProperty(nameof(Parent))]
        public virtual ICollection<CAT_SubjectCategory> Children { get; set; }
            = new List<CAT_SubjectCategory>();
    }
}
