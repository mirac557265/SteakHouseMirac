using System.ComponentModel.DataAnnotations;

namespace SteakHouseMirac.ViewModels
{
    public class Login
    {
        [Required]
        [EmailAddress]
        public string? Email { get; set; }
       
        [Required]
        [StringLength(16, MinimumLength = 4)]
        [DataType(DataType.Password)]
        public string? Password { get; set; }
      

    }
}
