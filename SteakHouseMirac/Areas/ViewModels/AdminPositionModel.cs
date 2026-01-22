using System.ComponentModel.DataAnnotations;

namespace SteakHouseMirac.Areas.ViewModels
{
    public class AdminPositionModel
    {
        public int Id { get; set; }

        [Required]
        public string? Name { get; set; }

    }
}
