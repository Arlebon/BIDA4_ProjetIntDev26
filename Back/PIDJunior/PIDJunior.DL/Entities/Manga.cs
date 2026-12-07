using System;
using System.Collections.Generic;
using System.Text;

namespace PIDJunior.DL.Entities
{
    public class Manga    
    {
        public int Id { get; set; }

        public string ISBN { get; set; } = null!;

        public string Volume { get; set; } = null!;

        public bool SeriesFinished { get; set; }

        public List<Author> Authors { get; set; } = null!;

        public List<Genre> Genres { get; set; } = null!;

        public Series Series { get; set; } = null!;

        public Product Product { get; set; } = null!;

    }
}
