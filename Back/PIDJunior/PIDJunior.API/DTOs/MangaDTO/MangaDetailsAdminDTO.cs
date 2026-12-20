using PIDJunior.API.DTOs.AuthorDTO;
using PIDJunior.API.DTOs.GenreDTO;
using PIDJunior.DL.Entities;

namespace PIDJunior.API.DTOs.MangaDTO
{
    public class MangaDetailsAdminDTO
    {
        public int Id {  get; set; }
        public decimal PriceExVAT { get; set; }

        public decimal PriceVAT { get; set; }

        public int Quantity { get; set; }

        public int? StockAlert { get; set; }

        public int? DiscountValue { get; set; }

        public string ImagePath { get; set; } = null!;

        public string ISBN { get; set; } = null!;

        public string Summary { get; set; } = null!;

        public string Volume { get; set; } = null!;

        public DateOnly ReleaseDate { get; set; }

        public Series Series { get; set; } = null!;

        public List<GenreListDTO> Genres { get; set; } = null!;

        public List<AuthorListDTO> Authors { get; set; } = null!;
    }
}
