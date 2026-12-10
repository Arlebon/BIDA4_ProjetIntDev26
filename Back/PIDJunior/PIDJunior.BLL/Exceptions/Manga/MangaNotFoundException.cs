using System;
using System.Collections.Generic;
using System.Text;

namespace PIDJunior.BLL.Exceptions.Manga
{
    public class MangaNotFoundException : NotFoundException
    {
        public MangaNotFoundException(object content) : base(content) { }

        public MangaNotFoundException() : base("Manga not found") { }
    }
}
