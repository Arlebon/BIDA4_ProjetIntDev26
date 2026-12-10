using System.ComponentModel.DataAnnotations;

namespace PIDJunior.API.DTOs.Manga
{
    public class MangaAddFormDTO
    {

        [Required]
        [Range(0 , Double.MaxValue)]
        public decimal PriceExVAT { get; set; }
        [Required]
        [Range(0, Double.MaxValue)]
        public decimal PriceVAT { get; set; }
        [Required]
        [Range(0, Int32.MaxValue)]
        public int Quantity { get; set; }
        [Required]
        [Range(0, Int32.MaxValue)]
        public int StockAlert { get; set; }
        [Required]
        [Range(0, 100)]
        public int DiscountValue { get; set; }
        [Required]
        [MaxLength(255)]
        public string ImagePath { get; set; } = null!;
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
        public bool SeriesFinished { get; set; }
        [Required]
        public int SeriesId { get; set; }
        [Required]
        public List<int> GenresId { get; set; } = null!;
        [Required]
        public List<int> AuthorsId { get; set; } = null!;
    }
}
