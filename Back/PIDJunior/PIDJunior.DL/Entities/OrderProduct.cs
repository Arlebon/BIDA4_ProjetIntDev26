using System;
using System.Collections.Generic;
using System.Text;

namespace PIDJunior.DL.Entities
{
    public class OrderProduct
    {
        public int OrderId { get; set; }

        public decimal PriceVATAtOrder { get; set; }

        public int ProductId { get; set; }

        public Product Product { get; set; } = null!;

        public int Quantity { get; set; }

    }
}
