using INVITAE.Data.Data;
using INVITAE.Data.Entities;
using INVITAE.Web.ViewModels.Profiles;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace INVITAE.Web.Controllers
{
    [Authorize]
    [AutoValidateAntiforgeryToken]
    public class ProfilesController : Controller
    {
        private readonly ApplicationDbContext context;

        public ProfilesController(ApplicationDbContext context)
        {
            this.context = context;
        }

        [HttpGet]
        public IActionResult Edit()
        {
            ApplicationUser? account = FindUser();
            if (account == null || !account.IsActive)
            {
                return NotFound();
            }

            EditProfileViewModel profileForm = new EditProfileViewModel();
            profileForm.Name = account.Name;
            profileForm.Address = account.Address;
            profileForm.PhoneNumber = account.PhoneNumber;
            profileForm.IsPrivate = account.IsPrivate;
            return View(profileForm);
        }

        [HttpPost]
        public IActionResult Edit(EditProfileViewModel profileForm)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    ApplicationUser? account = FindUser();
                    if (account == null || !account.IsActive)
                    {
                        return NotFound();
                    }

                    account.Name = profileForm.Name;
                    account.Address = profileForm.Address;
                    account.PhoneNumber = profileForm.PhoneNumber;
                    account.IsPrivate = profileForm.IsPrivate;
                    context.SaveChanges();
                    ViewBag.Message = "Dina uppgifter är sparade.";
                }
                catch (Exception)
                {
                    ModelState.AddModelError("", "Uppgifterna kunde inte sparas. Försök igen senare.");
                }
            }
            return View(profileForm);
        }

        // Hämtar den inloggade användaren
        private ApplicationUser? FindUser()
        {
            string? userName = User.Identity?.Name;
            return context.Users.FirstOrDefault(user => user.UserName == userName);
        }
    }
}