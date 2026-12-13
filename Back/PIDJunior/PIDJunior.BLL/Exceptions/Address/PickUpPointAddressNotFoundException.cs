using System;
using System.Collections.Generic;
using System.Text;

namespace PIDJunior.BLL.Exceptions.Address
{
    internal class PickUpPointAddressNotFoundException : NotFoundException
    {
        public PickUpPointAddressNotFoundException(object content) : base(content) { }

        public PickUpPointAddressNotFoundException() : base("PickUpPoint Not Found") { }
    }
}
