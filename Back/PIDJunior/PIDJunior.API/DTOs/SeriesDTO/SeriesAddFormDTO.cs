using System.ComponentModel.DataAnnotations;

namespace PIDJunior.API.DTOs.SeriesDTO
{
    public class SeriesAddFormDTO
    {

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = null!;
    }
}
