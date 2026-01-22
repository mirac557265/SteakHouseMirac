using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SteakHouseMirac.ViewModels;

namespace SteakHouseMirac.Controllers
{
    public class AccountController(UserManager<IdentityUser> _userManager , SignInManager<IdentityUser> _signManager) : Controller
    {
        public IActionResult Sign()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Sign(Sign model)
        {
            if (ModelState.IsValid)
            {
                var user = new IdentityUser() { Email = model.Email, UserName = model.Username };

                var result = await _userManager.CreateAsync(user, model.Password!);

                if (result.Succeeded)
                {
                    await _signManager.SignInAsync(user, false);
                    return RedirectToAction("Index", "Home");
                }
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }

            }


            return View(model);
        }


        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Login(Login model)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByEmailAsync(model.Email!);

                if (user != null)
                {
                    var result = await _signManager.PasswordSignInAsync(user, model.Password!, false, false);

                    if (result.Succeeded)
                    {
                        return RedirectToAction("Index", "Home");
                    }
                    else
                    {
                        ModelState.AddModelError("", "Sifre Yanlisdir");
                    }

                    
                }
                else
                {
                    ModelState.AddModelError("", "Email Yanlisdir");
                }
            }


            return View(model);
        }


        public async Task<IActionResult> Logout()
        {
            await _signManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }
    }
}
