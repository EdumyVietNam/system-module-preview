using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using Presentation.Common.Constants;
using Presentation.Model.Interfaces;

namespace Presentation.Models
{
    [Table("UserActionTokens")]
    [Index(nameof(TokenHash), IsUnique = true)]
    public class UserActionToken:BaseEntity
    {
        public string UserId { get; set; } = null!;
        public string TokenHash { get; set; } = null!;
        public string Email { get; set; } = null!;

        public TokenType Type { get; set; }

        public DateTime ExpiresAt { get; set; }
        public DateTime? UsedAt { get; set; }

        [ForeignKey(nameof(UserId))]
        public ApplicationUser User { get; set; } = null!;
    }
}
