using System.ComponentModel.DataAnnotations.Schema;

namespace INVITAE.Data.Entities
{
    public class UserCompetence
    {
        public string UserId { get; set; } = "";
        public int CompetenceId { get; set; }
        [ForeignKey(nameof(UserId))]
        public virtual ApplicationUser? User { get; set; }
        [ForeignKey(nameof(CompetenceId))]
        public virtual Competence? Competence { get; set; }
    }
}