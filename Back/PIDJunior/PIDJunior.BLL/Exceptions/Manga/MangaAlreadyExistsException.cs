using System;
using System.Collections.Generic;
using System.Text;

namespace PIDJunior.BLL.Exceptions.Manga
{
    internal class MangaAlreadyExistsException : AlreadyExistsException
    {
        public MangaAlreadyExistsException(object content) : base(content) { }

        public MangaAlreadyExistsException() : base("Manga already exist with this ISBN code") { }
    }
}
