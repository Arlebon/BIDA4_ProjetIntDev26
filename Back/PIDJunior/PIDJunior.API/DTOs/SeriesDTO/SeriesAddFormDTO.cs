using System.ComponentModel.DataAnnotations;

namespace PIDJunior.API.DTOs.SeriesDTO
{
    public class SeriesAddFormDTO
    {
        public int? Id { get; set; } 
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = null!;
    }
}
