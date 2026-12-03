using System;
using System.Collections.Generic;
using System.Text;

namespace PIDJunior.BLL.Exceptions
{
    public class AlreadyExistsException: PIDJuniorException
    {
        public AlreadyExistsException(object content) : base(409, content) { }
    }
}
