using System;
using System.Collections.Generic;
using System.Text;
using EntityToolbox;
using PIDJunior.DAL.Database;
using PIDJunior.DL.Entities;

namespace PIDJunior.DAL.Repositories
{
    public class AuthorRepository : BaseRepository<Author>
    {
        public AuthorRepository(PIDJuniorContext context) : base(context) { }

        public bool ExistByName(Author author)
        { return _set.Any(x => x.Name == author.Name); }

        public List<Author> GetAll(string? filter)
        {
            IQueryable<Author> query = _set.AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter))
                query = query.Where(gt => gt.Name.ToUpper().Contains(filter.ToUpper()));

            return query.OrderBy(gt => gt.Name).Take(10).ToList();
        }
    }
}
