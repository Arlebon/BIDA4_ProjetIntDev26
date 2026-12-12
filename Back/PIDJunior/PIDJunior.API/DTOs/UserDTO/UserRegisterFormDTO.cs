using System.ComponentModel.DataAnnotations;

namespace PIDJunior.API.DTOs.UserDTO
{
    public class UserRegisterFormDTO
    {
        [Required]
        [MaxLength(50)]
        public string Username { get; set; } = null!;

        [Required]
        [MaxLength(255)]
        [EmailAddress]
        public string Email { get; set; } = null!;

        [Required]
        [MaxLength(255)]
        public string Password { get; set; } = null!;
    }
}
