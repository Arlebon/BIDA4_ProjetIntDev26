using PIDJunior.API.DTOs.ShoppingCartDTO;
using PIDJunior.API.DTOs.ShoppingCartProductDTO;
using PIDJunior.DL.Entities;

namespace PIDJunior.API.Mappers
{
    public static class ShoppingCartMapper
    {
        public static ShoppingCartDetailsDTO ToShoppingCartDetails(this ShoppingCart cart)
        {
            return new ShoppingCartDetailsDTO()
            {
                Id = cart.Id,
                Products = cart.Products.Select(p => p.ToShoppingCartProductList()).ToList(),
            };
        }
    }
}
