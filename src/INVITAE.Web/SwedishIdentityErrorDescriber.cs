using Microsoft.AspNetCore.Identity;

namespace INVITAE.Web
{
    // Byter Identitys engelska felmeddelanden mot svenska
    public class SwedishIdentityErrorDescriber : IdentityErrorDescriber
    {
        public override IdentityError DuplicateUserName(string userName)
        {
            return CreateError(nameof(DuplicateUserName), "Det finns redan ett aktivt eller avslutat konto med den e-postadressen.");
        }

        public override IdentityError InvalidUserName(string? userName)
        {
            return CreateError(nameof(InvalidUserName), "E-postadressen innehåller tecken som inte är tillåtna.");
        }

        public override IdentityError PasswordMismatch()
        {
            return CreateError(nameof(PasswordMismatch), "Det nuvarande lösenordet är fel.");
        }

        public override IdentityError PasswordTooShort(int length)
        {
            return CreateError(nameof(PasswordTooShort), $"Lösenordet måste vara minst {length} tecken.");
        }

        public override IdentityError PasswordRequiresDigit()
        {
            return CreateError(nameof(PasswordRequiresDigit), "Lösenordet måste innehålla en siffra.");
        }

        public override IdentityError PasswordRequiresLower()
        {
            return CreateError(nameof(PasswordRequiresLower), "Lösenordet måste innehålla en liten bokstav.");
        }

        public override IdentityError PasswordRequiresUpper()
        {
            return CreateError(nameof(PasswordRequiresUpper), "Lösenordet måste innehålla en stor bokstav.");
        }

        public override IdentityError PasswordRequiresNonAlphanumeric()
        {
            return CreateError(nameof(PasswordRequiresNonAlphanumeric), "Lösenordet måste innehålla ett specialtecken.");
        }

        private IdentityError CreateError(string code, string description)
        {
            return new IdentityError { Code = code, Description = description };
        }
    }
}