using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace INVITAE.Data.Entities
{
    public class Experience
    {
        public int Id { get; set; }
        [Required]
        [StringLength(100)]
        public string Employer { get; set; } = "";
        [Required]
        [StringLength(100)]
        public string Role { get; set; } = "";
        [Range(1950, 2100)]
        public int StartYear { get; set; }
        [Range(1950, 2100)]
        public int? EndYear { get; set; }
        public string UserId { get; set; } = "";
        [ForeignKey(nameof(UserId))]
        public virtual ApplicationUser? User { get; set; }
    }
}