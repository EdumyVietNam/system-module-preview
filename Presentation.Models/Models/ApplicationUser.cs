using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Presentation.Common.Constants;

namespace Presentation.Models
{
    /// <summary>
    /// Người dùng hệ thống, kế thừa ASP.NET IdentityUser
    /// AspNetUsers
    /// </summary>
    [Index(nameof(GoogleId), IsUnique = true)]
    [Index(nameof(CreatedAt))]
    public class ApplicationUser : IdentityUser
    {
        /// <summary>
        /// Họ và tên đầy đủ
        /// </summary>
        public string FullName { get; set; } = "Guest";

        /// <summary>
        /// URL ảnh đại diện
        /// </summary>
        public string? AvatarUrl { get; set; }

        /// <summary>
        /// Ngày sinh
        /// </summary>
        public DateTime? DateOfBirth { get; set; }

        /// <summary>
        /// Giới tính
        /// </summary>
        public Gender? Gender { get; set; }

        /// <summary>
        /// Địa chỉ
        /// </summary>
        public string? Address { get; set; }

        /// <summary>
        /// Google ID (duy nhất) dùng cho đăng nhập Google
        /// </summary>
        public string? GoogleId { get; set; }

        /// <summary>
        /// Thời gian đăng nhập gần nhất
        /// </summary>
        public DateTime? LastLoginAt { get; set; }

        /// <summary>
        /// Thời gian tạo tài khoản
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        /// <summary>
        /// Thời gian cập nhật gần nhất
        /// </summary>
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Trạng thái tài khoản: Deleted = -1, InActive = 0, Active = 1
        /// </summary>
        public GeneralStatus Status { get; set; } = GeneralStatus.Active;

        /// <summary>
        /// Danh sách token của người dùng (quên mật khẩu, xác thực email)
        /// </summary>
        [InverseProperty("ApplicationUser")]
        public virtual ICollection<UserActionToken> ListUserActionToken { get; set; }
            = new List<UserActionToken>();
    }
}
