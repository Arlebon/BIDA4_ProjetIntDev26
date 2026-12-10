using System;
using System.Collections.Generic;
using System.Text;
using EntityToolbox;
using Microsoft.EntityFrameworkCore;
using PIDJunior.DAL.Database;
using PIDJunior.DL.Entities;

namespace PIDJunior.DAL.Repositories
{
    public class GenreRepository : BaseRepository<Genre>
    {
        public GenreRepository(PIDJuniorContext context) : base(context) { }

        public bool ExistByName(Genre genre)
        {  return _set.Any( x => x.Name == genre.Name );  }           
    }
}
