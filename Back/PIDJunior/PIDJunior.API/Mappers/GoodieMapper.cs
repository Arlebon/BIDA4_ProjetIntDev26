using PIDJunior.API.DTOs.GoodieDTO;
using PIDJunior.DL.Entities;
using System.Xml.Linq;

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
                PriceVAT = form.PriceVAT,
                PriceExVAT = Math.Round(form.PriceVAT / 1.21m, 2),
                Quantity = form.Quantity,
                StockAlert = form.StockAlert,
                DiscountValue = form.DiscountValue,
                ImagePath = "",
                Active = true,
                ReleaseDate = form.ReleaseDate,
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
                Type = goodie.Type.ToGoodieTypeDetailsDTO(),
                ImagePath = goodie.ImagePath,
                ReleaseDate= goodie.ReleaseDate,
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
                ReleaseDate = goodie.ReleaseDate,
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

        public static GoodieListAdminDTO ToGoodieListAdmin(this Goodie goodie)
        {
            return new GoodieListAdminDTO
            {
                Id = goodie.Id,
                Name = goodie.Name,
                EAN = goodie.EAN,
                PriceVAT = goodie.PriceVAT,
                Quantity = goodie.Quantity,
                DiscountValue = goodie.DiscountValue,
            };
        }

        public static Goodie MergeGoodieUpdateDTO(this Goodie goodie, GoodieUpdateDTO form)
        {
            goodie.Name = form.Name;
            goodie.Description = form.Description;
            goodie.EAN = form.EAN;
            goodie.PriceVAT = form.PriceVAT;
            goodie.PriceExVAT = Math.Round(goodie.PriceVAT / 1.21m, 2);
            goodie.Quantity = form.Quantity;
            goodie.StockAlert = form.StockAlert;
            goodie.DiscountValue = form.DiscountValue < 1 ? null : form.DiscountValue;
            goodie.ImagePath = form.ImagePath;
            goodie.ReleaseDate = form.ReleaseDate;
            
            return goodie;
        }

        public static GoodieCarrouselDTO ToGoodieCarrousel(this Goodie goodie)
        {
            return new GoodieCarrouselDTO
            {
                id = goodie.Id,
                titre = goodie.Name,
                description = goodie.Description,
                price = goodie.PriceVAT,
                imagePath = goodie.ImagePath,
                goodietype = goodie.Type.ToGoodieTypeDetailsDTO(),
            };
        }
    }
}
