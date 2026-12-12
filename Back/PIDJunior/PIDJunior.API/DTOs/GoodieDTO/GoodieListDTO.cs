using PIDJunior.DL.Entities;

namespace PIDJunior.API.DTOs.GoodieDTO
{
    public class GoodieListDTO
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public string Description { get; set; } = null!;

        public decimal PriceVAT { get; set; }

        public int Quantity { get; set; }

        public int? DiscountValue { get; set; }

        public string ImagePath { get; set; } = null!;

        public GoodieType Type { get; set; } = null!;
    }
}
