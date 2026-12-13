using PIDJunior.API.DTOs.OrderDTO;
using PIDJunior.API.DTOs.OrderDTO.AddressDTO;

using PIDJunior.DL.Entities;

namespace PIDJunior.API.Mappers
{
    public static class AddressMapper
    {
        public static Address ToAddress(this AddressAddFormDTO address)
        {
            return new Address()
            {
               Street = address.Street,
               Number = address.Number,
               City = address.City,
               PostalCode = address.PostalCode,
               IsPickupPoint = address.IsPickupPoint,
            };
        }
        public static AddressDetailsDTO ToAddressDTO( this Address adress)
        {
            return new AddressDetailsDTO
            {
                Id = adress.Id,
                Street = adress.Street,
                Number = adress.Number,
                City = adress.City,
                PostalCode = adress.PostalCode,
                IsPickupPoint = adress.IsPickupPoint,
            };
        }
    }
}
