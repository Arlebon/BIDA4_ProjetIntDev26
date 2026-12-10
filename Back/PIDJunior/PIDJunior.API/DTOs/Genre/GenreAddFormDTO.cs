using System.ComponentModel.DataAnnotations;

namespace PIDJunior.API.DTOs.Genre
{
    public class GenreAddFormDTO
    {

        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = null!;

    }
}
