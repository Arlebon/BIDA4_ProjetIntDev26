using System;
using System.Collections.Generic;
using System.Text;

namespace PIDJunior.DL.Entities
{
    public class Genre
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public List<Manga> Mangas { get; set; } = null!;
    }
}
