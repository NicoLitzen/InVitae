using System.ComponentModel.DataAnnotations;

namespace INVITAE.Web.ViewModels.Account
{
    public class CloseAccountViewModel
    {
        [Required(ErrorMessage = "Du måste ange ditt lösenord för att avsluta kontot.")]
        [DataType(DataType.Password)]
        [Display(Name = "Lösenord")]
        public string Password { get; set; } = "";
    }
}
