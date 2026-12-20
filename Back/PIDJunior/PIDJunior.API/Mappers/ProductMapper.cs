using PIDJunior.API.DTOs.ProductDTO;
using PIDJunior.BLL.Enums;
using PIDJunior.DL.Entities;

namespace PIDJunior.API.Mappers
{
    public static class ProductMapper
    {
        public static ProductAdminListDTO ToProductListAdmin(this Product product)
        {
            return product switch
                {
                    Manga manga => new ProductAdminListDTO
                    {
                        Id = manga.Id,
                        Name = manga.Series.Name + " Tome " + manga.Volume,
                        EAN = manga.ISBN,
                        PriceVAT = manga.PriceVAT,
                        Quantity = manga.Quantity,
                        DiscountValue = manga.DiscountValue,
                        ProductType = ProductType.Manga
                    },

                    Goodie goodie => new ProductAdminListDTO
                    {
                        Id = goodie.Id,
                        Name = goodie.Name,
                        EAN = goodie.EAN,
                        PriceVAT = goodie.PriceVAT,
                        Quantity = goodie.Quantity,
                        DiscountValue = goodie.DiscountValue,
                        ProductType = ProductType.Goodie
                    },
                    _ => throw new ArgumentException("Type de produit non reconnu")
                };
           }
    }
}
