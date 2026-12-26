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

        public Author Resolve(Author author)
        {
            if (author.Id > 0)
            {
                var exist = GetOne(author.Id);
                if (exist != null)
                    return exist;
            }
            var existByName = GetByName(author.Name);
            if (existByName != null)
                return existByName;
            Add(author);
            return author;
        }

        private Author? GetByName(string name)
        {
            return _set.FirstOrDefault(s => s.Name == name);
        }
    }
}
