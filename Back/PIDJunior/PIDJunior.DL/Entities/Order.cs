using System;
using System.Collections.Generic;
using System.Text;

namespace PIDJunior.DL.Entities
{
    public class Order
    {
        public int Id { get; set; }

        public decimal TotalPrice { get; set; }

        public DateTime DeliveryDate { get; set; }

        public DateTime OrderDate { get; set; }

        public string OrderStatus { get; set; } = null!;

        public string CustomerFirstName { get; set; } = null!;

        public string CustomerLastName { get; set; } = null!;

        public string CustomerPhoneNumber { get; set; } = null!;

        public List<OrderProduct> OrderProducts { get; set; } = null!;

        public User User { get; set; } = null!;

        public Address Address { get; set; } = null!;

    }
}
