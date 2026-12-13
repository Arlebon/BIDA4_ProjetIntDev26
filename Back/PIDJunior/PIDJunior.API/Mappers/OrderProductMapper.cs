using PIDJunior.API.DTOs.OrderDTO.OrderProductDTO;
using PIDJunior.DL.Entities;

namespace PIDJunior.API.Mappers
{
    public static class OrderProductMapper
    {

        public static OrderProductListDTO ToOrderProductDetails (this OrderProduct orderProduct)
        {
            string name;

            if (orderProduct.Product is Manga manga)
                name = $"{manga.Series.Name} vol.{manga.Volume}";
            else
                name = ((Goodie)orderProduct.Product).Name;
            return new OrderProductListDTO
            {
                ProductId = orderProduct.ProductId,
                PriceVATATOrder = orderProduct.PriceVATAtOrder,
                Quantity = orderProduct.Quantity,
                Name = name
            };
        }
    }
}
