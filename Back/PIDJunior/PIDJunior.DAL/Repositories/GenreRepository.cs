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

        public List<Genre> GetAll(string? filter)
        {
            IQueryable<Genre> query = _set.AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter))
                query = query.Where(gt => gt.Name.ToUpper().Contains(filter.ToUpper()));

            return query.OrderBy(gt => gt.Name).Take(10).ToList();
        }
    }
}
