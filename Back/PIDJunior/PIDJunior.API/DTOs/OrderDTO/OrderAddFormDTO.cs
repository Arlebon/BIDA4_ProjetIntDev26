using System.ComponentModel.DataAnnotations;
using PIDJunior.API.DTOs.OrderDTO.AddressDTO;

namespace PIDJunior.API.DTOs.OrderDTO
{
    public class OrderAddFormDTO
    {
        [Required]
        public int UserId   { get; set; }
        [Required]
        public decimal TotalPrice { get; set; }
        [Required]
        public DateTime DeliveryDate { get; set; }
        [Required]
        [MaxLength(50)]
        public string CustomerFirstName { get; set; } = null!;
        [Required]
        [MaxLength(50)]
        public string CustomerLastName { get; set; } = null!;
        [Required]
        [MaxLength(50)]
        public string CustomerPhoneNumber { get; set; } = null!;
        [Required]
        public AddressAddFormDTO AddressDTO { get; set; } = null!;

    }
}
