using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Presentation.Common.Constants;

namespace Presentation.Model.Interfaces
{
    public class BaseEntity : IBaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [Column(TypeName = "varchar(50)")]
        public string? Code { get; set; } = string.Empty;

        [Column(TypeName = "datetime(6)")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Column(TypeName = "varchar(255)")]
        public string? CreatedBy { get; set; } = "";

        public GeneralStatus Status { get; set; } = GeneralStatus.Active;
    }
}
