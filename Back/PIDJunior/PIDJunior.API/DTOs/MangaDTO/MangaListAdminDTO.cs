using PIDJunior.API.DTOs.AuthorDTO;
using PIDJunior.API.DTOs.GenreDTO;

namespace PIDJunior.API.DTOs.MangaDTO
{
    public class MangaListAdminDTO
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public string ISBN { get; set; } = null!;

        public decimal PriceVAT { get; set; }

        public int Quantity { get; set; }

        public int? DiscountValue { get; set; }

        public string Genre { get; set; } = null!;

        public string Author { get; set; } = null!;
    }
}
