using PIDJunior.API.DTOs.ShoppingCartProductDTO;

namespace PIDJunior.API.DTOs.ShoppingCartDTO
{
    public class ShoppingCartDetailsDTO
    {
        public int Id { get; set; }

        public List<ShoppingCartProductListDTO> Products { get; set; } = null!;
    }
}
