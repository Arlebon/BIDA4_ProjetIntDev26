using System;
using System.Collections.Generic;
using System.Text;

namespace PIDJunior.BLL.Exceptions.User
{
    public class UserBadRequestException: BadRequestException
    {
        public UserBadRequestException(string message) : base(message) { }

        public UserBadRequestException() : base("Bad request") { }
    }
}
