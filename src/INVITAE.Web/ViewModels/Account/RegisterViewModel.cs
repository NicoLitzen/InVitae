using System.ComponentModel.DataAnnotations;

namespace INVITAE.Web.ViewModels.Account
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Du måste ange ditt namn.")]
        [StringLength(100, ErrorMessage = "Namnet får vara högst 100 tecken.")]
        [RegularExpression(@"^[^0-9@]+$", ErrorMessage = "Namnet får inte innehålla siffror eller @.")]
        [Display(Name = "Namn")]
        public string Name { get; set; } = "";

        [Required(ErrorMessage = "Du måste ange en e-postadress.")]
        [RegularExpression(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", ErrorMessage = "E-postadressen är inte giltig.")]
        [StringLength(256, ErrorMessage = "E-postadressen får vara högst 256 tecken.")]
        [Display(Name = "E-post")]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "Du måste ange ett lösenord.")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Lösenordet måste vara mellan 6 och 100 tecken.")]
        [DataType(DataType.Password)]
        [Display(Name = "Lösenord")]
        public string Password { get; set; } = "";

        [Required(ErrorMessage = "Du måste upprepa lösenordet.")]
        [Compare(nameof(Password), ErrorMessage = "Lösenorden är inte likadana.")]
        [DataType(DataType.Password)]
        [Display(Name = "Upprepa lösenord")]
        public string ConfirmPassword { get; set; } = "";
    }
}