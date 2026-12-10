using System;
using System.Collections.Generic;
using System.Text;

namespace PIDJunior.DL.Entities
{
    public class Manga : Product
    {

        public string ISBN { get; set; } = null!;

        public string Volume { get; set; } = null!;

        public bool SeriesFinished { get; set; }

        public string Summary { get; set; } = null!;

        public List<Author> Authors { get; set; } = null!;

        public List<Genre> Genres { get; set; } = null!;

        public Series Series { get; set; } = null!;

    }
}
