using System;
using System.Collections.Generic;
using System.Text;

namespace PIDJunior.BLL.Exceptions
{
    public class BadRequestException: PIDJuniorException
    {
        public BadRequestException(object content): base(400, content) { }
    }
}
