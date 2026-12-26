using System.ComponentModel.DataAnnotations;
using PIDJunior.API.DTOs.AuthorDTO;
using PIDJunior.API.DTOs.GenreDTO;
using PIDJunior.API.DTOs.SeriesDTO;

namespace PIDJunior.API.DTOs.MangaDTO
{
    public class MangaAddFormDTO
    {

        [Required]
        [Range(0, Double.MaxValue)]
        public decimal PriceVAT { get; set; }
        [Required]
        [Range(0, Int32.MaxValue)]
        public int Quantity { get; set; }
        [Range(0, Int32.MaxValue)]
        public int? StockAlert { get; set; }
        [Range(0, 100)]
        public int? DiscountValue { get; set; }

        [Required]
        [Length(13,13)]
        public string ISBN { get; set; } = null!;
        [Required]
        [MaxLength(255)]
        public string Summary { get; set; } = null!;
        [Required]
        [MaxLength(3)]
        public string Volume { get; set; } = null!;
        [Required]
        public SeriesAddFormDTO Series { get; set; } = null!;
        [Required]
        public List<GenreAddFormDTO> Genres { get; set; } = null!;
        [Required]
        public List<AuthorAddFormDTO> Authors { get; set; } = null!;

        public IFormFile? Image { get; set; } = null!;
    }
}
