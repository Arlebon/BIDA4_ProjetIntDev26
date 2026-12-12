using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace PIDJunior.API.DTOs.GoodieDTO
{
    public class GoodieUpdateDTO
    {
        [Required]
        [MaxLength(255)]
        public string Name { get; set; } = null!;

        [Required]
        [MaxLength(255)]
        public string Description { get; set; } = null!;

        [Required]
        [Length(13, 13)]
        [DefaultValue("0000000000000")]
        public string EAN { get; set; } = null!;
        [Required]
        [Range(0, Double.MaxValue)]
        public decimal PriceExVAT { get; set; }

        [Required]
        [Range(0, Double.MaxValue)]
        [DefaultValue(0)]
        public decimal PriceVAT { get; set; }

        [Required]
        [Range(0, Int32.MaxValue)]
        public int Quantity { get; set; } = 0;

        [Range(0, Int32.MaxValue)]
        public int StockAlert { get; set; }

        [Range(0, 100)]
        public int DiscountValue { get; set; }

        [Required]
        public string ImagePath { get; set; } = null!;

        [Required]
        public int IdType { get; set; }

        [Required]
        public DateOnly ReleaseDate { get; set; }
    }
}
