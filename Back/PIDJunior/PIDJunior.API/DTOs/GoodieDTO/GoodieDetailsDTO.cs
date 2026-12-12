using PIDJunior.DL.Entities;

namespace PIDJunior.API.DTOs.GoodieDTO
{
    public class GoodieDetailsDTO
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public string Description { get; set; } = null!;

        public string EAN { get; set; } = null!;

        public decimal PriceVAT { get; set; }

        public int Quantity { get; set; }

        public int? DiscountValue { get; set; }

        public string ImagePath { get; set; } = null!;

        public DateOnly ReleaseDate { get; set; }
    }
}
