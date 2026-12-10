using PIDJunior.API.DTOs.Author;
using PIDJunior.API.DTOs.Genre;
using PIDJunior.API.DTOs.Manga;
using PIDJunior.DL.Entities;

namespace PIDJunior.API.Mappers
{
    public static class MangaMapper
    {

        public static Manga ToManga(this MangaAddFormDTO form)
        {
            return new Manga
            {
                PriceExVAT = form.PriceExVAT,
                PriceVAT = form.PriceVAT,
                Quantity = form.Quantity,
                StockAlert = form.StockAlert,
                DiscountValue = form.DiscountValue,
                ImagePath = form.ImagePath,
                ISBN = form.ISBN,
                Summary = form.Summary,
                Volume = form.Volume,
                SeriesFinished = form.SeriesFinished,
            };
        }

        public static MangaListDTO ToMangaListDTO(this Manga manga)
        {
            return new MangaListDTO
            {
                Id = manga.Id,
                PriceVAT = manga.PriceVAT,
                Quantity = manga.Quantity,
                ImagePath = manga.ImagePath,
                Summary = manga.Summary,
                Volume = manga.Volume,
                series = manga.Series
            };
        }

        public static MangaDetailsAdminDTO ToMangaDetailsAmdin(this Manga manga)
        {
            return new MangaDetailsAdminDTO
            {
                Id = manga.Id,
                PriceExVAT = manga.PriceExVAT,
                PriceVAT = manga.PriceVAT,
                Quantity = manga.Quantity,
                StockAlert = manga.StockAlert,
                DiscountValue = manga.DiscountValue,
                ImagePath = manga.ImagePath,
                ISBN = manga.ISBN,
                Summary = manga.Summary,
                Volume = manga.Volume,
                SeriesFinished = manga.SeriesFinished,
                Authors = manga.Authors.Select(a => new AuthorListDTO
                {
                    Id = a.Id,
                    Name = a.Name
                }).ToList(),
                Genres = manga.Genres.Select(g => new GenreListDTO
                {
                    Id = g.Id,
                    Name = g.Name
                }).ToList(),
                Series = manga.Series,
            };
        }
        public static MangaDetailsDTO ToMangaDetails(this Manga manga)
        {
            return new MangaDetailsDTO
            {
                Id = manga.Id,
                PriceVAT = manga.PriceVAT,
                Quantity = manga.Quantity,
                DiscountValue = manga.DiscountValue,
                ImagePath = manga.ImagePath,
                ISBN = manga.ISBN,
                Summary = manga.Summary,
                Volume = manga.Volume,
                SeriesFinished = manga.SeriesFinished,
                Authors = manga.Authors.Select( a => new AuthorListDTO
                {
                    Id = a.Id,
                    Name = a.Name
                }).ToList(),
                Genres = manga.Genres.Select(g => new GenreListDTO
                {
                    Id = g.Id,
                    Name = g.Name
                }).ToList(),
                Series = manga.Series,
            };
        }
    }
}
