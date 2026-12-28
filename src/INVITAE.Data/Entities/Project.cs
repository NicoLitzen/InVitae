using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace INVITAE.Data.Entities
{
    public class Project
    {
        public int Id { get; set; }
        [Required]
        [StringLength(100)]
        public string Title { get; set; } = "";
        [Required]
        [StringLength(1000)]
        public string Description { get; set; } = "";
        public DateTimeOffset CreatedAt { get; set; }
        public string CreatorId { get; set; } = "";
        [ForeignKey(nameof(CreatorId))]
        public virtual ApplicationUser? Creator { get; set; }
        public virtual List<ProjectMember> Members { get; set; }

        public Project()
        {
            Members = new List<ProjectMember>();
        }
    }
}