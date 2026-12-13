
namespace PIDJunior.API.DTOs.OrderDTO
{
    public class OrderListDTO
    {

        public int Id { get; set; }

        public string Texte { get; set; } = null!;
       
        public decimal TotalPrice { get; set; }

        public string OrderStatus { get; set; } = null!;
    }
}
