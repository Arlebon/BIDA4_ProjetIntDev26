using System;
using System.Collections.Generic;
using System.Text;

namespace PIDJunior.BLL.Exceptions
{
    public class ConflitException: PIDJuniorException
    {
        public ConflitException(object content) : base(409, content) { }
    }
}
