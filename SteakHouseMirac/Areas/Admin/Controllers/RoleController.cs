using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SteakHouseMirac.Areas.ViewModels;

namespace SteakHouseMirac.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class RoleController(RoleManager<IdentityRole> _roleManager) : Controller
    {
        
        public IActionResult Index()
        {
            var roles = _roleManager.Roles.Select(r => new AdminRoleModel() { Id = r.Id, Name = r.Name }).ToList();

            return View(roles);
        }

        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(AdminRoleModel model)
        {
            if (ModelState.IsValid)
            {
                var role = new IdentityRole() { Name = model.Name };
                await _roleManager.CreateAsync(role);
                return RedirectToAction("Index");
            }


            return View(model);
        }

        public async Task<IActionResult> Delete (string id)
        {
            var role = await  _roleManager.FindByIdAsync(id);

            await _roleManager.DeleteAsync(role!);

            return RedirectToAction("Index");


        }


    }
}
