using System.ComponentModel.DataAnnotations;

namespace PIDJunior.API.DTOs.Series
{
    public class SeriesAddFormDTO
    {

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = null!;
    }
}
