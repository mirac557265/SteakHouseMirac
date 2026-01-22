using System.ComponentModel.DataAnnotations;

namespace SteakHouseMirac.Areas.ViewModels.User
{
    public class AdminUserCreateModel
    {
        [Required]
        [EmailAddress]
        public string? Email { get; set; }
        [Required]
        [StringLength(32, MinimumLength = 3)]
        public string? Username { get; set; }
        [Required]
        [StringLength(16, MinimumLength = 4)]
        [DataType(DataType.Password)]
        public string? Password { get; set; }
        [Required]
        [StringLength(16, MinimumLength = 4)]
        [DataType(DataType.Password)]
        [Compare("Password")]
        public string? ConfirmPassword { get; set; }

        [Required]
        public string? RoleName { get; set; }
    }
}
