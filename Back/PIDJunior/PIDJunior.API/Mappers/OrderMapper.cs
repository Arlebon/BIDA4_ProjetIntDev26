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
                Texte = "Order date : " + order.OrderDate.ToString(),
            };
        }

        public static OrderDetailsDTO ToOrderDetails(this Order order)
        {
            return new OrderDetailsDTO
            {
                Id = order.Id,
                TotalPrice = order.TotalPrice,
                DeliveryDate = order.DeliveryDate,
                OrderDate = order.OrderDate,
                OrderStatus = order.OrderStatus,
                CustomerFirstName = order.CustomerFirstName,
                CustomerLastName = order.CustomerLastName,
                CustomerPhoneNumber = order.CustomerPhoneNumber,
                OrderProducts = order.OrderProducts.Select(x => x.ToOrderProductDetails()).ToList(),
                Address = order.Address.ToAddressDTO(),

            };

        }

    }
}
