namespace PIDJunior.API.DTOs.OrderDTO.OrderProductDTO
{
    public class OrderProductListDTO
    {
        public int ProductId { get; set; }

        public string Name { get; set; } = null!;

        public decimal PriceVATATOrder { get; set; }

        public int Quantity { get; set; }
    }
}
