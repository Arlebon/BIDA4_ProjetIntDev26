using System;
using System.Collections.Generic;
using System.Text;

namespace PIDJunior.BLL.Exceptions.Author
{
    public class AuthorAlreadyExistException : AlreadyExistsException
    {
        public AuthorAlreadyExistException(object content) : base(content) { }

        public AuthorAlreadyExistException() : base("This Author Already Exist") { }
    }
}
