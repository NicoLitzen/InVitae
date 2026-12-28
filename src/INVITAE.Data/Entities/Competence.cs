using System.ComponentModel.DataAnnotations;

namespace INVITAE.Data.Entities
{
    public class Competence
    {
        public int Id { get; set; }
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = "";
        public virtual List<UserCompetence> Users { get; set; }

        public Competence()
        {
            Users = new List<UserCompetence>();
        }
    }
}