namespace PIDJunior.API.DTOs.OrderDTO.AddressDTO
{
    public class AddressDetailsDTO
    {
        public int Id { get; set; }

        public string Street { get; set; } = null!;

        public string Number { get; set; } = null!;

        public string City { get; set; } = null!;

        public string PostalCode { get; set; } = null!;

        public bool IsPickupPoint { get; set; }
    }
}
