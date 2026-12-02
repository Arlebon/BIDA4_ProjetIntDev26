using System;
using System.Collections.Generic;
using System.Text;

namespace PIDJunior.DL.Entities
{
    public class Address
    {
        public int Id { get; set; }

        public string Street { get; set; } = null!;

        public string Number { get; set; } = null!;

        public string City { get; set; } = null!;

        public string PostalCode   { get; set; } = null!;

        public Boolean PickupPoint  { get; set; }

    }
}
