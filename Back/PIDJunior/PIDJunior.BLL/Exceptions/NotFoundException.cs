using System;
using System.Collections.Generic;
using System.Text;

namespace PIDJunior.BLL.Exceptions
{
    public class NotFoundException: PIDJuniorException
    {
        public NotFoundException(object content): base(404, content) { }
    }
}
