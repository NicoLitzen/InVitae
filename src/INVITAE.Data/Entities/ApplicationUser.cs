using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace INVITAE.Data.Entities
{
    public class ApplicationUser : IdentityUser
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = "";
        [StringLength(200)]
        public string? Address { get; set; }
        public string? ImagePath { get; set; }
        public bool IsPrivate { get; set; }
        public bool IsActive { get; set; } = true;
        public int ProfileViews { get; set; }

        public virtual List<UserCompetence> Competences { get; set; }
        public virtual List<Education> Educations { get; set; }
        public virtual List<Experience> Experiences { get; set; }
        public virtual List<Project> CreatedProjects { get; set; }
        public virtual List<ProjectMember> Projects { get; set; }
        public virtual List<Message> ReceivedMessages { get; set; }

        public ApplicationUser()
        {
            Competences = new List<UserCompetence>();
            Educations = new List<Education>();
            Experiences = new List<Experience>();
            CreatedProjects = new List<Project>();
            Projects = new List<ProjectMember>();
            ReceivedMessages = new List<Message>();
        }
    }
}