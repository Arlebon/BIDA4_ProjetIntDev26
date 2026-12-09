using PIDJunior.API.DTOs.Goodie;
using PIDJunior.DL.Entities;

namespace PIDJunior.API.Mappers
{
    public static class GoodieMapper
    {
        public static Goodie ToGoodie(this GoodieAddDTO form)
        {
            return new Goodie
            {
                Name = form.Name,
                Description = form.Description,
                EAN = form.EAN,
                PriceExVAT = form.PriceExVAT,
                PriceVAT = form.PriceVAT,
                Quantity = form.Quantity,
                StockAlert = form.StockAlert,
                DiscountValue = form.DiscountValue,
                ImagePath = form.ImagePath,
                Active = form.Active,
            };
        }

        public static GoodieDetailsAdminDTO ToGoodieDetailsAdmin(this Goodie goodie)
        {
            return new GoodieDetailsAdminDTO
            {
                Id = goodie.Id,
                Name = goodie.Name,
                Description = goodie.Description,
                EAN = goodie.EAN,
                PriceExVAT = goodie.PriceExVAT,
                PriceVAT = goodie.PriceVAT,
                Quantity = goodie.Quantity,
                StockAlert = goodie.StockAlert,
                DiscountValue = goodie.DiscountValue,
                Type = goodie.Type,
            };
        }

        public static GoodieDetailsDTO ToGoodieDetails(this Goodie goodie)
        {
            return new GoodieDetailsDTO
            {
                Id = goodie.Id,
                Name = goodie.Name,
                Description = goodie.Description,
                EAN = goodie.EAN,
                PriceVAT = goodie.PriceVAT,
                Quantity = goodie.Quantity,
                DiscountValue = goodie.DiscountValue,
                ImagePath = goodie.ImagePath,
            };
        }

        public static GoodieListDTO ToGoodieList(this Goodie goodie)
        {
            return new GoodieListDTO
            {
                Id = goodie.Id,
                Name = goodie.Name,
                Description = goodie.Description,
                PriceVAT = goodie.PriceVAT,
                Quantity = goodie.Quantity,
                DiscountValue = goodie.DiscountValue,
                ImagePath = goodie.ImagePath,
                Type = goodie.Type,
            };
        }
    }
}
