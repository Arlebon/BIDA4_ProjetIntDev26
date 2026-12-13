using System;
using System.Collections.Generic;
using System.Text;

namespace PIDJunior.BLL.Exceptions.GoodieType
{
    public class GoodieTypeAlreadyExistsException : ConflitException
    {
        public GoodieTypeAlreadyExistsException(string message) : base(message) { }

        public GoodieTypeAlreadyExistsException() : base("This type of goodies already exists") { }
    }
}
