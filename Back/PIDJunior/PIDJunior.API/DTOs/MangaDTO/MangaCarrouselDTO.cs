using PIDJunior.API.DTOs.AuthorDTO;
using PIDJunior.API.DTOs.GenreDTO;

namespace PIDJunior.API.DTOs.MangaDTO
{
    public class MangaCarrouselDTO
    {
        public int id { get; set;  }
        public string titre { get; set; } = null!;
        public string description { get; set; } = null!;
        public decimal price {  get; set; }
        public string imagePath { get; set; } = null!;
        public List<AuthorListDTO> authors { get; set; } = null!;
        public List<GenreListDTO> genres { get; set; } = null!;
    }
}
