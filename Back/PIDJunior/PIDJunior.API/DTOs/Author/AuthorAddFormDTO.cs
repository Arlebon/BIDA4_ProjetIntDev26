using System.ComponentModel.DataAnnotations;

namespace PIDJunior.API.DTOs.Author
{
    public class AuthorAddFormDTO
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = null!;
    }
}
