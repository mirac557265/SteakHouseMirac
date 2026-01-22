using System.ComponentModel.DataAnnotations;

namespace SteakHouseMirac.Areas.ViewModels.Chef
{
    public class AdminChefCreateModel
    {
        

        [Required]
        [StringLength(50 , MinimumLength = 3)]
        public string? Name { get; set; }
        [Required]

        public IFormFile? Image { get; set; }

        [Required]
        public int PositionId { get; set; }
    }
}
