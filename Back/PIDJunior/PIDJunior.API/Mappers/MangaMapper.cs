using PIDJunior.API.DTOs.MangaDTO;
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
                DiscountValue = form.DiscountValue < 1 ? null : form.DiscountValue,
                ImagePath = form.ImagePath,
                ISBN = form.ISBN,
                Summary = form.Summary,
                Volume = form.Volume,
                SeriesFinished = form.SeriesFinished,
                Active = true,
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

        public static MangaDetailsAdminDTO ToMangaDetailsAdminDTO(this Manga manga)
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
                ReleaseDate = manga.ReleaseDate,
                Authors = manga.Authors.Select(a => a.ToAuthorListDTO()).ToList(),
                Genres = manga.Genres.Select(g => g.ToGenreListDTO()).ToList(),
                Series = manga.Series,
            };
        }
        public static MangaListAdminDTO ToMangaListAdminDTO(this Manga manga)
        {
            return new MangaListAdminDTO
            {
                Id = manga.Id,
                PriceVAT = manga.PriceVAT,
                Quantity = manga.Quantity,
                DiscountValue = manga.DiscountValue,
                ISBN = manga.ISBN,
                Name = manga.Series.Name + " Tome " + manga.Volume.ToString(),
                Authors = manga.Authors.Select(a => a.ToAuthorListDTO()).ToList(),
                Genres = manga.Genres.Select(g => g.ToGenreListDTO()).ToList(),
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
                Authors = manga.Authors.Select(a => a.ToAuthorListDTO()).ToList(),
                Genres = manga.Genres.Select(g => g.ToGenreListDTO()).ToList(),
                Series = manga.Series,
            };
        }
        public static MangaCarrouselDTO ToMangaCarrouselDTO(this Manga manga)
        {
            return new MangaCarrouselDTO
            {
                id = manga.Id,
                titre = manga.Series.Name + ", " + manga.Volume,
                description = manga.Summary,
                price = manga.PriceVAT,
                imagePath = manga.ImagePath,
                authors = manga.Authors.Select(a => a.ToAuthorListDTO()).ToList(),
                genres = manga.Genres.Select(g=> g.ToGenreListDTO()).ToList(),
            };
        }
    }
}
