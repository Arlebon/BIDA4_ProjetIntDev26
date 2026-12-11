using System;
using System.Collections.Generic;
using System.Text;

namespace PIDJunior.DL.Entities
{
    public class Product
    {
        public int Id { get; set; }

        public decimal PriceExVAT { get; set; } 

        public decimal PriceVAT { get; set; } 

        public int Quantity { get; set; } 

        public int? StockAlert{ get; set; } 

        public int? DiscountValue { get; set; }

        public bool Active { get; set; }

        public string ImagePath { get; set; } = null!;

        public DateTime CreationDate { get; set; }

    }
}
