using PIDJunior.API.DTOs.GoodieTypeDTO;
namespace PIDJunior.API.DTOs.GoodieDTO
{
    public class GoodieDetailsAdminDTO
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public string Description { get; set; } = null!;

        public string EAN { get; set; } = null!;

        public decimal PriceExVAT { get; set; }

        public decimal PriceVAT { get; set; }

        public int Quantity { get; set; }

        public int? StockAlert { get; set; }

        public int? DiscountValue { get; set; }

        public GoodieTypeDetailsDTO Type { get; set; } = null!;

        public string ImagePath { get; set; } = null!;

        public DateOnly ReleaseDate { get; set; }
    }
}
