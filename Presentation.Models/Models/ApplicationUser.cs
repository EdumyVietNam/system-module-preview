using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Presentation.Common.Constants;

namespace Presentation.Models
{
    [Index(nameof(GoogleId), IsUnique = true)]
    [Index(nameof(CreatedAt))]
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; } = "Guest";
        public string? AvatarUrl { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public Gender? Gender { get; set; }
        public string? Address { get; set; }

        public string? GoogleId { get; set; }
        public DateTime? LastLoginAt { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }
        public GeneralStatus Status { get; set; } = GeneralStatus.Active;

        public ICollection<UserActionToken> ActionTokens { get; set; } = new List<UserActionToken>();
    }
}
