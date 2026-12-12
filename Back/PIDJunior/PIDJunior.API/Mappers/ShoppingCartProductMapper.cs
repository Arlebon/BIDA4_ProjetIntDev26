using PIDJunior.API.DTOs.ShoppingCartProductDTO;
using PIDJunior.DL.Entities;

namespace PIDJunior.API.Mappers
{
    public static class ShoppingCartProductMapper
    {
        public static ShoppingCartProductListDTO ToShoppingCartProductList(this ShoppingCartProduct product)
        {
            string name;

            if (product.Product is Manga manga)
                name = $"{manga.Series.Name} vol.{manga.Volume}";
            else
                name = ((Goodie)product.Product).Name;

            return new ShoppingCartProductListDTO()
            {
                ProductId = product.ProductId,
                Name = name,
                PriceVAT = product.Product.PriceVAT,
                Quantity = product.Quantity,
            };
        }

        public static ShoppingCartProduct ToShoppingCartProduct(this ShoppingCartProductDTO dto)
        {
            return new ShoppingCartProduct()
            {
                ProductId = dto.ProductId,
                Quantity = dto.Quantity,
            };
        }
    }
}
