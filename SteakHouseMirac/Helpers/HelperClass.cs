using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SteakHouseMirac.Areas.ViewModels.Chef;
using SteakHouseMirac.Contexts;

namespace SteakHouseMirac.Helpers
{
    public class HelperClass
    {
        public static void SelectPosition(DataContext _context , dynamic ViewBag)
        {
            var positions = _context.Positions.Select(p => new { p.Id, p.Name }).ToList();
            ViewBag.Positions = new SelectList(positions, "Id", "Name");
        }
        public static async Task CreateImage(IFormFile Image , string fileName)
        {
            var path = Path.Combine("wwwroot", "images", fileName);
            using (var stream = new FileStream(path, FileMode.Create))
            {
                await Image.CopyToAsync(stream);
            }
        }
    }
}
