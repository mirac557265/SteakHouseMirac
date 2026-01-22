using System.ComponentModel.DataAnnotations;

namespace SteakHouseMirac.Areas.ViewModels.Chef
{
    public class AdminChefUpdateModel
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50 , MinimumLength = 3)]
        public string? Name { get; set; }

        public IFormFile? Image { get; set; }

        [Required]
        public int PositionId { get; set; }
    }
}
