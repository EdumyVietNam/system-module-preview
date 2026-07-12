using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using Presentation.Common.Constants;
using Presentation.Model.Interfaces;

namespace Presentation.Models
{
    /// <summary>
    /// Lưu trữ token phục vụ quên mật khẩu, xác thực email, v.v.
    /// UserActionTokens
    /// </summary>
    [Table("UserActionTokens")]
    [Index(nameof(TokenHash), IsUnique = true)]
    public class UserActionToken : BaseEntity
    {
        /// <summary>
        /// FK đến người dùng sở hữu token
        /// </summary>
        public string ApplicationUserId { get; set; } = null!;

        /// <summary>
        /// Mã hash của token (duy nhất)
        /// </summary>
        public string TokenHash { get; set; } = null!;

        /// <summary>
        /// Email liên kết với token
        /// </summary>
        public string Email { get; set; } = null!;

        /// <summary>
        /// Loại token: ForgotPassword, EmailVerification, v.v.
        /// </summary>
        public TokenType Type { get; set; }

        /// <summary>
        /// Thời gian hết hạn token
        /// </summary>
        public DateTime ExpiresAt { get; set; }

        /// <summary>
        /// Thời gian token được sử dụng (null nếu chưa dùng)
        /// </summary>
        public DateTime? UsedAt { get; set; }

        /// <summary>
        /// Người dùng sở hữu token
        /// </summary>
        [ForeignKey(nameof(ApplicationUserId))]
        public virtual ApplicationUser ApplicationUser { get; set; } = null!;
    }
}
