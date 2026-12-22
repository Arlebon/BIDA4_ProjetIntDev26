using PIDJunior.API.DTOs.GoodieTypeDTO;

namespace PIDJunior.API.DTOs.GoodieDTO
{
    public class GoodieCarrouselDTO
    {
        public int id {  get; set; }
        public string titre { get; set; } = null!;
        public string description { get; set; } = null!;
        public decimal price { get; set; }
        public string imagePath { get; set; } = null!;
        public GoodieTypeDetailsDTO goodietype { get; set; } = null!;
    }
}
