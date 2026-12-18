using PIDJunior.BLL.Enums;
namespace PIDJunior.API.DTOs.ProductDTO
{
    public class ProductAdminListDTO
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public string EAN { get; set; } = null!;

        public decimal PriceVAT { get; set; }

        public int Quantity { get; set; }

        public int? DiscountValue { get; set; }

        public  ProductType  ProductTypeEnum { get; set; }
    }
}
