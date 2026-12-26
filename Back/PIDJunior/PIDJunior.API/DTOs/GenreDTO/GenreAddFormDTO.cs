using System.ComponentModel.DataAnnotations;

namespace PIDJunior.API.DTOs.GenreDTO
{
    public class GenreAddFormDTO
    {
        public int? Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = null!;

    }
}
