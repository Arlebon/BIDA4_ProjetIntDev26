using System.ComponentModel.DataAnnotations;
using Entity = PIDJunior.DL.Entities ;
namespace PIDJunior.API.DTOs.Manga
{
    public class MangaListDTO
    {
        public int Id { get; set; }

        public decimal PriceVAT { get; set; }

        public int? DiscoutnValue { get; set; }

        public int Quantity { get; set; }

        public string ImagePath { get; set; } = null!;

        public string Summary { get; set; } = null!;

        public string Volume { get; set; } = null!;

        public Entity.Series series { get; set; } = null!;
 
    }
}
