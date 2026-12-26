using System;
using System.Collections.Generic;
using System.Text;

namespace PIDJunior.BLL.Exceptions.User
{
    public class UserNotFoundException: NotFoundException
    {
        public UserNotFoundException(string message) : base(message) { }

        public UserNotFoundException() : base("User not found") { }
    }
}
