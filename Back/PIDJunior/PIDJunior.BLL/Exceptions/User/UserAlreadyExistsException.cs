using System;
using System.Collections.Generic;
using System.Text;

namespace PIDJunior.BLL.Exceptions.User
{
    public class UserAlreadyExistsException: AlreadyExistsException
    {
        public UserAlreadyExistsException(string message) : base(message) { }

        public UserAlreadyExistsException(): base("User already exists") { }
    }
}
