using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using SteakHouseMirac.Areas.ViewModels;
using SteakHouseMirac.Contexts;
using SteakHouseMirac.Models;

namespace SteakHouseMirac.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class PositionController(DataContext _context) : Controller
    {
        public IActionResult Index()
        {
            var positions = _context.Positions.Select(p => new AdminPositionModel() { Id = p.Id, Name = p.Name }).ToList();

            return View(positions);
        }

        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]

        public async Task<IActionResult> Create(AdminPositionModel model)
        {
            if (ModelState.IsValid)
            {
                var position = new Position() { Name = model.Name };

                await _context.Positions.AddAsync(position);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");

            }

            return View();
        }

        public IActionResult Update(int id)
        {
            var position = _context.Positions.Select(p => new AdminPositionModel() { Id = p.Id , Name = p.Name}).FirstOrDefault(p => p.Id == id);
            return View(position);

        }
        [HttpPost]
        public async Task<IActionResult> Update(int id , AdminPositionModel model)
        {
            var position = _context.Positions.FirstOrDefault(p => p.Id == id);
            position.Name = model.Name;
             _context.Positions.Update(position);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");

        }
    }
}
