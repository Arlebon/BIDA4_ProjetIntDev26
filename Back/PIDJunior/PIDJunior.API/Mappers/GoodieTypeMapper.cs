using PIDJunior.API.DTOs.GoodieTypeDTO;
using PIDJunior.DL.Entities;

namespace PIDJunior.API.Mappers
{
    public static class GoodieTypeMapper
    {
        public static GoodieType ToGoodieType(this GoodieTypeAddDTO form)
        {
            return new GoodieType()
            {
                Name = form.Name,
            };
        }

        public static GoodieTypeListDTO ToGoodieTypeList(this GoodieType type)
        {
            return new GoodieTypeListDTO()
            {
                Id = type.Id,
                Name = type.Name,
            };
        }
    }
}
