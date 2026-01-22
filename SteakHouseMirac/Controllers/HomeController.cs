using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SteakHouseMirac.Contexts;
using SteakHouseMirac.Models;
using SteakHouseMirac.ViewModels;

namespace SteakHouseMirac.Controllers
{
    public class HomeController(DataContext _context) : Controller
    {
        
        public IActionResult Index()
        {
            var chefs = _context.Chefs.Select(c => new ChefViewModel() { Name = c.Name, ImagePath = c.ImagePath, Position = c.Position!.Name }).ToList();

            return View(chefs);
        }

       
    }
}
