using System.ComponentModel.DataAnnotations;

namespace INVITAE.Web.ViewModels.Account
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Du måste ange din e-postadress.")]
        [RegularExpression(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", ErrorMessage = "E-postadressen är inte giltig.")]
        [Display(Name = "E-post")]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "Du måste ange ditt lösenord.")]
        [DataType(DataType.Password)]
        [Display(Name = "Lösenord")]
        public string Password { get; set; } = "";

        [Display(Name = "Kom ihåg mig")]
        public bool RememberMe { get; set; }
    }
}