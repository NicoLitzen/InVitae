using INVITAE.Data.Entities;
using INVITAE.Web.ViewModels.Account;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace INVITAE.Web.Controllers
{
    // Hanterar registrering, inloggning, byte av lösenord och avslut av konto
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public AccountController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        // 1.1 Registrera konto
        [HttpGet]
        public IActionResult Register()
        {
            return View(new RegisterViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            ApplicationUser user = new ApplicationUser();
            user.Name = model.Name;
            user.Email = model.Email;
            user.UserName = model.Email;

            // CreateAsync hashar lösenordet, så det sparas aldrig i klartext
            IdentityResult result = await _userManager.CreateAsync(user, model.Password);

            if (!result.Succeeded)
            {
                AddErrors(result);
                return View(model);
            }

            await _signInManager.SignInAsync(user, isPersistent: false);
            return RedirectToAction("Index", "Home");
        }

        // 1.2 Logga in
        [HttpGet]
        public IActionResult Login(string? returnUrl)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View(new LoginViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl)
        {
            ViewData["ReturnUrl"] = returnUrl;

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            ApplicationUser? user = await _userManager.FindByEmailAsync(model.Email);

            // Ett avslutat konto får samma meddelande som ett konto som inte finns
            if (user == null || !user.IsActive)
            {
                ModelState.AddModelError("", "Fel e-postadress eller lösenord.");
                return View(model);
            }

            var result = await _signInManager.PasswordSignInAsync(user, model.Password, model.RememberMe, lockoutOnFailure: false);

            if (!result.Succeeded)
            {
                ModelState.AddModelError("", "Fel e-postadress eller lösenord.");
                return View(model);
            }

            // Skicka tillbaka användaren till sidan som krävde inloggning, men bara om den finns på vår sajt
            if (Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction("Index", "Home");
        }

        // 1.2 Logga ut
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        // 1.3 Byt lösenord
        [Authorize]
        [HttpGet]
        public IActionResult ChangePassword()
        {
            return View(new ChangePasswordViewModel());
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            ApplicationUser? user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction("Login");
            }

            IdentityResult result = await _userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);

            if (!result.Succeeded)
            {
                AddErrors(result);
                return View(model);
            }

            // Uppdaterar inloggningen, annars loggas användaren ut när lösenordet har ändrats
            await _signInManager.RefreshSignInAsync(user);

            TempData["Message"] = "Ditt lösenord är ändrat.";
            return RedirectToAction("ChangePassword");
        }

        // 1.4 Avsluta konto
        [Authorize]
        [HttpGet]
        public IActionResult CloseAccount()
        {
            return View(new CloseAccountViewModel());
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CloseAccount(CloseAccountViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            ApplicationUser? user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction("Login");
            }

            bool isCorrectPassword = await _userManager.CheckPasswordAsync(user, model.Password);

            if (!isCorrectPassword)
            {
                ModelState.AddModelError("", "Lösenordet är fel.");
                return View(model);
            }

            // Kontot tas inte bort, det blir bara inaktivt
            user.IsActive = false;
            IdentityResult result = await _userManager.UpdateAsync(user);

            if (!result.Succeeded)
            {
                AddErrors(result);
                return View(model);
            }

            // Gör att kontot även loggas ut i andra webbläsare (inom ungefär en halvtimme)
            await _userManager.UpdateSecurityStampAsync(user);
            await _signInManager.SignOutAsync();

            TempData["Message"] = "Ditt konto är avslutat.";
            return RedirectToAction("Login");
        }

        // Lägger in felen från Identity så att de visas i formuläret
        private void AddErrors(IdentityResult result)
        {
            foreach (IdentityError error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }
        }
    }
}
