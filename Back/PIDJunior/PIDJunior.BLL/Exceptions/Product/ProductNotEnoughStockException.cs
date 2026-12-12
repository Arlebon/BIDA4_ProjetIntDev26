using System;
using System.Collections.Generic;
using System.Text;

namespace PIDJunior.BLL.Exceptions.Product
{
    public class ProductNotEnoughStockException : BadRequestException
    {
        public ProductNotEnoughStockException(string message) : base(message) { }

        public ProductNotEnoughStockException() : base("Not enough product in stock") { }
    }
}
