using System;
using System.Collections.Generic;
using System.Text;

namespace PIDJunior.BLL.Exceptions.Product
{
    public class ProductPriceChangeException : ConflitException
    {
        public ProductPriceChangeException(object content) : base(content) { }

        public ProductPriceChangeException() : base("The price of a product has changed") { }
    }
}
