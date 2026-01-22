using System.ComponentModel.DataAnnotations;

namespace SteakHouseMirac.Areas.ViewModels
{
    public class AdminRoleModel
    {
        public string? Id { get; set; }
        [Required]
        [StringLength(32 , MinimumLength = 4)]
        public string? Name { get; set; }

    }
}
