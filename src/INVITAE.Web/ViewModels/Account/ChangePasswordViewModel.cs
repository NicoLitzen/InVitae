using System.ComponentModel.DataAnnotations;

namespace INVITAE.Web.ViewModels.Account
{
    public class ChangePasswordViewModel
    {
        [Required(ErrorMessage = "Du måste ange ditt nuvarande lösenord.")]
        [DataType(DataType.Password)]
        [Display(Name = "Nuvarande lösenord")]
        public string CurrentPassword { get; set; } = "";

        [Required(ErrorMessage = "Du måste ange ett nytt lösenord.")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Lösenordet måste vara mellan 6 och 100 tecken.")]
        [DataType(DataType.Password)]
        [Display(Name = "Nytt lösenord")]
        public string NewPassword { get; set; } = "";

        [Required(ErrorMessage = "Du måste upprepa det nya lösenordet.")]
        [Compare(nameof(NewPassword), ErrorMessage = "Lösenorden är inte likadana.")]
        [DataType(DataType.Password)]
        [Display(Name = "Upprepa nytt lösenord")]
        public string ConfirmPassword { get; set; } = "";
    }
}
