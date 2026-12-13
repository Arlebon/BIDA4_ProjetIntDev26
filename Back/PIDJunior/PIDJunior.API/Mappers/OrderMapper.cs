using PIDJunior.API.DTOs.OrderDTO;
using PIDJunior.DL.Entities;

namespace PIDJunior.API.Mappers
{
    public static class OrderMapper
    {
        public static Order ToOrder(this OrderAddFormDTO form)
        {
            return new Order
            {
                TotalPrice = form.TotalPrice,
                DeliveryDate = form.DeliveryDate,
                CustomerFirstName = form.CustomerFirstName,
                CustomerLastName = form.CustomerLastName,
                CustomerPhoneNumber = form.CustomerPhoneNumber,
                Address = form.AddressDTO.ToAddress()
            };
        }
        public static OrderListDTO ToOrderListDTO(this Order order)
        {
            return new OrderListDTO
            {
                Id = order.Id,
                TotalPrice = order.TotalPrice,
                OrderStatus = order.OrderStatus,
                Texte = order.OrderDate.ToString(),
            };
        }

    }
}
