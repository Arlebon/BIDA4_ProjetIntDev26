using System;
using System.Collections.Generic;
using System.Text;

namespace PIDJunior.BLL.Exceptions.Genre
{
    public class GenreNotFoundException : NotFoundException
    {
        public GenreNotFoundException(object content) : base(content) { }

        public GenreNotFoundException() : base("Genre not found") { }
    }
}
