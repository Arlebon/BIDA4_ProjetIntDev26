using System;
using System.Collections.Generic;
using System.Text;

namespace PIDJunior.DL.Entities
{
    public class ShoppingCart
    {
        public int Id { get; set; }

        public User User { get; set; } = null!;

        public List<ShoppingCartProduct> Products { get; set; } = null!;

        public DateTime LastModifiedDate { get; set; }
    }
}
