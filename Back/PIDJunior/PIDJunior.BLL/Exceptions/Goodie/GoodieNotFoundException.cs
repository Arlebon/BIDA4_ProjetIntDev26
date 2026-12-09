using System;
using System.Collections.Generic;
using System.Text;

namespace PIDJunior.BLL.Exceptions.Goodie
{
    public class GoodieNotFoundException: NotFoundException
    {
        public GoodieNotFoundException(string message) : base(message) { }

        public GoodieNotFoundException(): base("Goodie not found") { }
    }
}
