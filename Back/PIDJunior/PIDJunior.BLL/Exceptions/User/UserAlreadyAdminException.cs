using System;
using System.Collections.Generic;
using System.Text;

namespace PIDJunior.BLL.Exceptions.User
{
    public class UserAlreadyAdminException: ConflitException
    {
        public UserAlreadyAdminException(string message) : base(message) { }

        public UserAlreadyAdminException(): base("This user is already admin") { }
    }
}
