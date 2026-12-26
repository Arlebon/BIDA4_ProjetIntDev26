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

        public Genre Resolve(Genre genre)
        {
            if (genre.Id > 0)
            {
                var exist = GetOne(genre.Id);
                if (exist != null)
                    return exist;
            }
            var existByName = GetByName(genre.Name);
            if (existByName != null)
                return existByName;
            Add(genre);
            return genre;
        }

        private Genre? GetByName(string name)
        {
            return _set.FirstOrDefault(s => s.Name == name);
        }
    }
}
