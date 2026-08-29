using System.ComponentModel.DataAnnotations.Schema;
using Presentation.Model.Interfaces;

namespace Presentation.Models
{
    /// <summary>
    /// Bình luận đánh giá khóa học
    /// <para>Mỗi khóa học có thể có nhiều bình luận, mỗi người dùng có thể bình luận nhiều khóa học</para>
    /// <para>Hỗ trợ reply nested qua ParentCommentId</para>
    /// CourseComments
    /// </summary>
    [Table("CourseComments")]
    public class CourseComment : BaseEntity
    {
        /// <summary>
        /// FK đến người dùng bình luận
        /// </summary>
        [Column(TypeName = "varchar(36)")]
        public string UserId { get; set; } = string.Empty;

        /// <summary>
        /// Người dùng bình luận
        /// </summary>
        [ForeignKey(nameof(UserId))]
        public virtual ApplicationUser? User { get; set; }

        /// <summary>
        /// FK đến khóa học được bình luận
        /// </summary>
        public int CourseId { get; set; }

        /// <summary>
        /// Khóa học được bình luận
        /// </summary>
        [ForeignKey(nameof(CourseId))]
        public virtual Course? Course { get; set; }

        /// <summary>
        /// Nội dung bình luận
        /// </summary>
        [Column(TypeName = "text")]
        public string Content { get; set; } = string.Empty;

        /// <summary>
        /// FK đến bình luận cha (null nếu là bình luận gốc, hỗ trợ reply)
        /// </summary>
        public int? ParentCommentId { get; set; }

        /// <summary>
        /// Bình luận cha
        /// </summary>
        [ForeignKey(nameof(ParentCommentId))]
        public virtual CourseComment? ParentComment { get; set; }

        /// <summary>
        /// Đánh giá sao (1-5, null nếu không đánh giá)
        /// </summary>
        public int? Rating { get; set; }

        /// <summary>
        /// Danh sách bình luận con (replies)
        /// </summary>
        [InverseProperty(nameof(ParentComment))]
        public virtual ICollection<CourseComment> Replies { get; set; } = new List<CourseComment>();
    }
}
