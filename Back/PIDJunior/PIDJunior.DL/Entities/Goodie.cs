using System;
using System.Collections.Generic;
using System.Text;

namespace PIDJunior.DL.Entities
{
    public class Goodie: Product
    {
        public string Name { get; set; } = null!;

        public string Description { get; set; } = null!;

        public string EAN { get; set; } = null!;

        public GoodieType Type { get; set; } = null!;
    }
}
