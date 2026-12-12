using System;
using System.Collections.Generic;
using System.Text;

namespace PIDJunior.BLL.Exceptions.Cart
{
    public class CartNotFoundException : NotFoundException
    {
        public CartNotFoundException(string message) : base(message) { }

        public CartNotFoundException() : base("Cart not found") { }
    }
}
