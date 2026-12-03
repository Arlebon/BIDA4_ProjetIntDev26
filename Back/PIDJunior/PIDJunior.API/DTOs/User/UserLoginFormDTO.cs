using System.ComponentModel.DataAnnotations;

namespace PIDJunior.API.DTOs.User
{
    public class UserLoginFormDTO
    {
        [Required]
        [MaxLength(255)]
        public string Login { get; set; } = null!;

        [Required]
        [MaxLength(255)]
        public string Password { get; set; } = null!;
    }
}
