using System;
using System.Collections.Generic;
using System.Text;

namespace PIDJunior.BLL.Exceptions.Genre
{
    public class GenreAlreadyExistException : ConflitException
    {
        public GenreAlreadyExistException(object content) : base(content) { }

        public GenreAlreadyExistException() : base("This Genre Already Exist") { }
    }
}
