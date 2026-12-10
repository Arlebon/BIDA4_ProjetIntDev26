using System;
using System.Collections.Generic;
using System.Text;

namespace PIDJunior.BLL.Exceptions.Author
{
    public class AuthorNotFoundException : NotFoundException
    {
        public AuthorNotFoundException(object content) : base(content) { }

        public AuthorNotFoundException() : base("Author not found") { }
    }

}
