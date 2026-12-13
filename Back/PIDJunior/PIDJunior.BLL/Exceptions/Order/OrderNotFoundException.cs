using System;
using System.Collections.Generic;
using System.Text;

namespace PIDJunior.BLL.Exceptions.Order
{
    public class OrderNotFoundException : ConflitException
    {
        public OrderNotFoundException(object content) : base(content) { }

        public OrderNotFoundException() : base("Order Not Found") { }
    }
}
