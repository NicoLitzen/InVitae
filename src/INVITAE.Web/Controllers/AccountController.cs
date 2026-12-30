using INVITAE.Data.Data;
using INVITAE.Data.Entities;
using INVITAE.Web.ViewModels.Account;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace INVITAE.Web.Controllers
{
    // Hanterar registrering, inloggning, byte av lösenord och avslut av konto
    [AutoValidateAntiforgeryToken]
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly SignInManager<ApplicationUser> signInManager;
        private readonly ApplicationDbContext context;

        public AccountController(UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager, ApplicationDbContext context)
        {
            this.userManager = userManager;
            this.signInManager = signInManager;
            this.context = context;
        }

        // 1.1 Registrera konto
        [HttpGet]
        public IActionResult Register()
        {
            return View(new RegisterViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel registerForm)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    ApplicationUser account = new ApplicationUser();
                    account.Name = registerForm.Name;
                    account.Email = registerForm.Email;
                    account.UserName = registerForm.Email;

                    var createResult = await userManager.CreateAsync(account, registerForm.Password);
                    if (createResult.Succeeded)
                    {
                        await signInManager.SignInAsync(account, isPersistent: false);
                        return RedirectToAction("Index", "Home");
                    }
                    AddErrors(createResult);
                }
                catch (Exception)
                {
                    ModelState.AddModelError("", "Kontot kunde inte skapas. Försök igen senare.");
                }
            }
            return View(registerForm);
        }

        // 1.2 Logga in
        [HttpGet]
        public IActionResult Login()
        {
            return View(new LoginViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel loginForm)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    ApplicationUser? account = FindUser(loginForm.Email);
                    if (account != null && account.IsActive)
                    {
                        var loginResult = await signInManager.PasswordSignInAsync(
                            loginForm.Email, loginForm.Password,
                            isPersistent: loginForm.RememberMe, lockoutOnFailure: true);
                        if (loginResult.Succeeded)
                        {
                            return RedirectToAction("Index", "Home");
                        }
                    }
                    ModelState.AddModelError("", "Inloggningen misslyckades. Kontrollera uppgifterna. " +
                        "Efter flera felförsök på ett aktivt konto spärras kontot en stund.");
                }
                catch (Exception)
                {
                    ModelState.AddModelError("", "Något gick fel. Försök igen senare.");
                }
            }
            return View(loginForm);
        }

        // 1.2 Logga ut
        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await signInManager.SignOutAsync();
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
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel passwordForm)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    ApplicationUser? account = FindUser(User.Identity?.Name);
                    if (account != null)
                    {
                        var changeResult = await userManager.ChangePasswordAsync(
                            account, passwordForm.CurrentPassword, passwordForm.NewPassword);
                        if (changeResult.Succeeded)
                        {
                            await signInManager.SignOutAsync();
                            return RedirectToAction("Login");
                        }
                        AddErrors(changeResult);
                    }
                }
                catch (Exception)
                {
                    ModelState.AddModelError("", "Lösenordet kunde inte ändras. Försök igen senare.");
                }
            }
            return View(passwordForm);
        }

        // 1.4 Avsluta konto (början)
        [Authorize]
        [HttpGet]
        public IActionResult CloseAccount()
        {
            return View(new CloseAccountViewModel());
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> CloseAccount(CloseAccountViewModel closeForm)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    ApplicationUser? account = FindUser(User.Identity?.Name);
                    if (account != null)
                    {
                        var passwordCheck = await signInManager.PasswordSignInAsync(
                            account.UserName ?? "", closeForm.Password,
                            isPersistent: false, lockoutOnFailure: false);
                        if (passwordCheck.Succeeded)
                        {
                            account.IsActive = false;
                            context.SaveChanges();
                            await userManager.UpdateSecurityStampAsync(account);
                            await signInManager.SignOutAsync();
                            TempData["Message"] = "Ditt konto är avslutat.";
                            return RedirectToAction("Login");
                        }
                        ModelState.AddModelError("", "Lösenordet är fel.");
                    }
                }
                catch (Exception)
                {
                    ModelState.AddModelError("", "Kontot kunde inte avslutas. Försök igen senare.");
                }
            }
            return View(closeForm);
        }

        // Hämtar användaren med det angivna användarnamnet
        private ApplicationUser? FindUser(string? userName)
        {
            return context.Users.FirstOrDefault(u => u.UserName == userName);
        }

        // Visar Identitys fel i formuläret
        private void AddErrors(IdentityResult result)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }
        }
    }
}