using PIDJunior.DL.Entities;

namespace PIDJunior.API.DTOs.GoodieDTO
{
    public class GoodieListAdminDTO
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public string EAN { get; set; } = null!;

        public decimal PriceVAT { get; set; }

        public int Quantity { get; set; }

        public int? DiscountValue { get; set; }
    }
}
