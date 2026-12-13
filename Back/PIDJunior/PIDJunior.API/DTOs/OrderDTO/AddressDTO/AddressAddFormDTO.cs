using System.ComponentModel.DataAnnotations;

namespace PIDJunior.API.DTOs.OrderDTO.AddressDTO
{
    public class AddressAddFormDTO
    {

        [Required]
        [MaxLength(255)]
        public string Street { get; set; } = null!;
        [Required]
        [MaxLength(10)]
        public string Number { get; set; } = null!;
        [Required]
        [MaxLength(255)]
        public string City { get; set; } = null!;
        [Required]
        [MaxLength(10)]
        public string PostalCode { get; set; } = null!;
        [Required]
        public bool IsPickupPoint { get; set; }
    }
}
