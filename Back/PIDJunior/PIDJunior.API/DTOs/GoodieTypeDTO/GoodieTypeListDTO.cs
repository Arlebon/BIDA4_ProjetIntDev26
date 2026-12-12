using PIDJunior.API.DTOs.GenericDTO;

namespace PIDJunior.API.DTOs.GoodieTypeDTO
{
    public class GoodieTypeListDTO : PaginatedListDTO<GoodieTypeListDTO>
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;
    }
}
