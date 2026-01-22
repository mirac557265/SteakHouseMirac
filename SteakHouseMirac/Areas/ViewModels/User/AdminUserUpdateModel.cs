using System.ComponentModel.DataAnnotations;

namespace SteakHouseMirac.Areas.ViewModels.User
{
    public class AdminUserUpdateModel
    {
        public string Id { get; set; }
        [Required]
        [EmailAddress]
        public string? Email { get; set; }
        [Required]
        [StringLength(32, MinimumLength = 3)]
        public string? Username { get; set; }
        [StringLength(16, MinimumLength = 4)]
        [DataType(DataType.Password)]
        public string? Password { get; set; }
        [StringLength(16, MinimumLength = 4)]
        [DataType(DataType.Password)]
        [Compare("Password")]
        public string? ConfirmPassword { get; set; }

        public string? RoleName { get; set; }
    }
}
