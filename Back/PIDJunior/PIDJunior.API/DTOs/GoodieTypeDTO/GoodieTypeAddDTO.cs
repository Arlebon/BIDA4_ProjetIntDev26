using System.ComponentModel.DataAnnotations;

namespace PIDJunior.API.DTOs.GoodieTypeDTO
{
    public class GoodieTypeAddDTO
    {
        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = null!;
    }
}
