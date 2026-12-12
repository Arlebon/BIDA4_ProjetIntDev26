namespace PIDJunior.API.DTOs.ShoppingCartProductDTO
{
    public class ShoppingCartProductListDTO
    {
        public int ProductId { get; set; }

        public string Name { get; set; } = null!;

        public decimal PriceVAT { get; set; }

        public int Quantity { get; set; }
    }
}
