using System;
using System.Collections.Generic;
using System.Text;

namespace PIDJunior.BLL.Exceptions.Common
{
    public class RegexBadRequestException : BadRequestException
    {
        public RegexBadRequestException(object content) : base(content) { }

        public RegexBadRequestException() : base("Regex inccorect") { }
    }
}
