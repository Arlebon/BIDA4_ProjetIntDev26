using PIDJunior.DL.Entities;
using System.ComponentModel.DataAnnotations;

namespace PIDJunior.API.DTOs.Goodie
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

        public GoodieType Type { get; set; } = null!;
    }
}
