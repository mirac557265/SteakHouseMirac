using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SteakHouseMirac.Areas.ViewModels.User;

namespace SteakHouseMirac.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class UserController(UserManager<IdentityUser> _userManager, RoleManager<IdentityRole> _roleManager) : Controller
    {
        public IActionResult Index()
        {
            var users = _userManager.Users.Select(u => new AdminUserViewModel() { Email = u.Email, Username = u.UserName, Id = u.Id }).ToList();


            return View(users);
        }

        public IActionResult Create()
        {
            var roles = _roleManager.Roles.Select(r => new { r.Id, r.Name }).ToList();

            ViewBag.Roles = new SelectList(roles, "Name", "Name");

            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(AdminUserCreateModel model)
        {
            var roles = _roleManager.Roles.Select(r => new { r.Id, r.Name }).ToList();

            ViewBag.Roles = new SelectList(roles, "Name", "Name");

            if (ModelState.IsValid)
            {
                var user = new IdentityUser() { Email = model.Email, UserName = model.Username };

                var result =  await _userManager.CreateAsync(user, model.Password!);

                if (result.Succeeded)
                {
                    await _userManager.AddToRoleAsync(user, model.RoleName!);
                    return RedirectToAction("Index");
                }
            }

            return View(model);
        }

        public IActionResult Update(string id)
        {
            var roles = _roleManager.Roles.Select(r => new { r.Id, r.Name }).ToList();

            ViewBag.Roles = new SelectList(roles, "Name", "Name");

            var user = _userManager.Users.Select(u => new AdminUserUpdateModel() { Email = u.Email, Username = u.UserName , Id = u.Id }).FirstOrDefault(u => u.Id == id);

            return View(user);
        }
        [HttpPost]
        public async Task<IActionResult> Update(string id , AdminUserUpdateModel model)
        {
            var roles = _roleManager.Roles.Select(r => new { r.Id, r.Name }).ToList();

            ViewBag.Roles = new SelectList(roles, "Name", "Name");

            if (ModelState.IsValid)
            {
                var user = _userManager.Users.FirstOrDefault(u => u.Id == id);

                if (user != null)
                {
                    user.Email = model.Email;
                    user.UserName = model.Email;

                    if (model.Password != null)
                    {
                        await _userManager.RemovePasswordAsync(user);

                        await _userManager.AddPasswordAsync(user, model.Password);

                    }
                   

                    if (model.RoleName != null)
                    {
                        var oldRoles = await _userManager.GetRolesAsync(user);
                        var oldRole = oldRoles.FirstOrDefault();


                        if (oldRole != null)
                        {
                            await _userManager.RemoveFromRoleAsync(user, oldRole);
                            await _userManager.AddToRoleAsync(user, model.RoleName);
                        }



                    }




                    return RedirectToAction("Index");

                }

            }

            return View(model);

        }
   

        public IActionResult Delete(string id)
        {
            var user = _userManager.Users.Select(u => new AdminUserViewModel() { Email = u.Email, Id = u.Id, Username = u.UserName }).FirstOrDefault(u => u.Id == id);


            return View(user);
        }
        [HttpPost]
        public async Task<IActionResult> Delete(string id , AdminUserViewModel model)
        {
            var user = _userManager.Users.FirstOrDefault(u => u.Id == id);

            await _userManager.DeleteAsync(user!);

            return RedirectToAction("Index");
        }


    }


   


}
