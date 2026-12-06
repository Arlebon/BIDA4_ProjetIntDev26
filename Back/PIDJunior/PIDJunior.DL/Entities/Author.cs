using System;
using System.Collections.Generic;
using System.Text;

namespace PIDJunior.DL.Entities
{
    public class Author
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public List<Manga> Mangas { get; set; } = null!;

    }
}
