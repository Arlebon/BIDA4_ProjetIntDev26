using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace PIDJunior.API.DTOs.ShoppingCartProductDTO
{
    public class ShoppingCartProductDTO
    {
        [Required]
        public int ProductId { get; set; }

        [Required]
        [Range(-1, int.MaxValue)]
        [DefaultValue(1)]
        public int Quantity { get; set; }
    }
}
