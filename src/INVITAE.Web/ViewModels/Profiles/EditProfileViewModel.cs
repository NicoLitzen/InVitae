using System.ComponentModel.DataAnnotations;

namespace INVITAE.Web.ViewModels.Profiles
{
    public class EditProfileViewModel
    {
        [Required(ErrorMessage = "Du måste ange ditt namn.")]
        [StringLength(100, ErrorMessage = "Namnet får vara högst 100 tecken.")]
        [RegularExpression(@"^[^0-9@]+$", ErrorMessage = "Namnet får inte innehålla siffror eller @.")]
        [Display(Name = "Namn")]
        public string Name { get; set; } = "";

        [StringLength(200, MinimumLength = 5, ErrorMessage = "Adressen måste vara mellan 5 och 200 tecken.")]
        [RegularExpression(@"^.*[a-zA-ZåäöÅÄÖ].*$", ErrorMessage = "Adressen måste innehålla bokstäver, t.ex. Storgatan 1.")]
        [Display(Name = "Adress")]
        public string? Address { get; set; }

        [StringLength(20, ErrorMessage = "Telefonnumret får vara högst 20 tecken.")]
        [RegularExpression(@"^\+?([ -]*[0-9]){7,15}[ -]*$", ErrorMessage = "Ange 7–15 siffror, t.ex. 070-123 45 67.")]
        [Display(Name = "Telefon")]
        public string? PhoneNumber { get; set; }

        public bool IsPrivate { get; set; }
    }
}