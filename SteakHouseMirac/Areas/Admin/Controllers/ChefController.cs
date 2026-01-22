using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SteakHouseMirac.Areas.ViewModels.Chef;
using SteakHouseMirac.Contexts;
using SteakHouseMirac.Helpers;
using SteakHouseMirac.Models;

namespace SteakHouseMirac.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ChefController(DataContext _context) : Controller
    {
        public IActionResult Index()
        {
            var chefs = _context.Chefs.Select(c => new AdminChefViewModel(){ Id = c.Id, Name = c.Name, ImagePath = c.ImagePath,  PositionName = c.Position!.Name }).ToList();

            return View(chefs);
        }

        public IActionResult Create()
        {
            HelperClass.SelectPosition(_context, ViewBag);

            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(AdminChefCreateModel model)
        {
            HelperClass.SelectPosition(_context, ViewBag);

            if (ModelState.IsValid)
            {
                var fileName = Path.GetRandomFileName() + ".jpg";
                await HelperClass.CreateImage(model.Image!, fileName);

                var chef = new Chef() { Name = model.Name, ImagePath = fileName, PositionId = model.PositionId };

                await _context.Chefs.AddAsync(chef);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");

            }

            return View(model);
        }

        public IActionResult Update(int id)
        {
            HelperClass.SelectPosition(_context, ViewBag);
            var chef = _context.Chefs.Select(c => new AdminChefUpdateModel() { Name = c.Name, PositionId = c.PositionId , Id = c.Id }).FirstOrDefault(c => c.Id == id);

            return View(chef);

        }
        [HttpPost]
        public async Task<IActionResult> Update(int id , AdminChefUpdateModel model)
        {
            HelperClass.SelectPosition(_context, ViewBag);

            if (ModelState.IsValid)
            {
                var chef = _context.Chefs.FirstOrDefault(c => c.Id == id);
               

                if (chef != null)
                {
                    if (model.Image != null)
                    {
                        var oldImage = chef.ImagePath;
                        var oldPath = Path.Combine("wwwroot", "images", oldImage);

                        if (System.IO.File.Exists(oldPath))
                        {
                            System.IO.File.Delete(oldPath);
                        }


                        var fileName = Path.GetRandomFileName() + ".jpg";
                        await HelperClass.CreateImage(model.Image, fileName);

                        chef.ImagePath = fileName;
                    }

                    chef.Name = model.Name;
                    chef.PositionId = model.PositionId;

                    _context.Chefs.Update(chef);
                    await _context.SaveChangesAsync();
                    return RedirectToAction("Index");


                }

            }



            return View(model);

        }

        public IActionResult Delete(int id)
        {
            var chef = _context.Chefs.Select(c => new AdminChefViewModel() { Id = c.Id , Name = c.Name , ImagePath = c.ImagePath , PositionName = c.Position!.Name}).FirstOrDefault(c => c.Id == id);

            return View(chef);
        }
        [HttpPost]
        public async Task<IActionResult> Delete(int id , AdminChefViewModel model)
        {
            var chef = _context.Chefs.FirstOrDefault(c => c.Id == id);

            if (chef!.ImagePath != null)
            {
                var deleteImage = Path.Combine("wwwroot", "images", chef.ImagePath);
                if (System.IO.File.Exists(deleteImage))
                {
                    System.IO.File.Delete(deleteImage);
                }

            }

            _context.Chefs.Remove(chef);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

    }
}
