using PIDJunior.API.DTOs.OrderDTO.AddressDTO;
using PIDJunior.API.DTOs.OrderDTO.OrderProductDTO;

namespace PIDJunior.API.DTOs.OrderDTO
{
    public class OrderDetailsDTO
    {
        public int Id { get; set; }

        public decimal TotalPrice { get; set; }

        public DateTime DeliveryDate { get; set; }

        public DateTime OrderDate { get; set; }

        public string OrderStatus { get; set; } = null!;

        public string CustomerFirstName { get; set; } = null!;

        public string CustomerLastName { get; set; } = null!;

        public string CustomerPhoneNumber { get; set; } = null!;

        public List<OrderProductListDTO> OrderProducts { get; set; } = null!;

        public AddressDetailsDTO Address { get; set; } = null!;
    }
}
