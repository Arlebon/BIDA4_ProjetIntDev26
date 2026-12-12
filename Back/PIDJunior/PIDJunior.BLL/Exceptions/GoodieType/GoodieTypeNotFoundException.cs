using System;
using System.Collections.Generic;
using System.Text;

namespace PIDJunior.BLL.Exceptions.GoodieType
{
    public class GoodieTypeNotFoundException : NotFoundException
    {
        public GoodieTypeNotFoundException(string message): base(message) { }

        public GoodieTypeNotFoundException(): base("Goodies type not found") { }
    }
}
