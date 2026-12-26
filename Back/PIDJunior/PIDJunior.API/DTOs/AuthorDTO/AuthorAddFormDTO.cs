using System.ComponentModel.DataAnnotations;

namespace PIDJunior.API.DTOs.AuthorDTO
{
    public class AuthorAddFormDTO
    {
        public int? Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = null!;
    }
}
