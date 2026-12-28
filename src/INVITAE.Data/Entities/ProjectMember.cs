using System.ComponentModel.DataAnnotations.Schema;

namespace INVITAE.Data.Entities
{
    public class ProjectMember
    {
        public string UserId { get; set; } = "";
        public int ProjectId { get; set; }
        [ForeignKey(nameof(UserId))]
        public virtual ApplicationUser? User { get; set; }
        [ForeignKey(nameof(ProjectId))]
        public virtual Project? Project { get; set; }
    }
}