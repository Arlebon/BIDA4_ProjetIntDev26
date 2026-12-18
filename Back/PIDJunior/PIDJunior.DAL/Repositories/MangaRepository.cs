using System;
using System.Collections.Generic;
using System.Text;
using EntityToolbox;
using Microsoft.EntityFrameworkCore;
using PIDJunior.DAL.Database;
using PIDJunior.DL.Entities;

namespace PIDJunior.DAL.Repositories
{
    public class MangaRepository : BaseRepository<Manga>
    {
        public MangaRepository(PIDJuniorContext context) : base(context) { }

        public bool ExistByISBN(Manga m)
        {
            return _set.Any(x => x.ISBN == m.ISBN);
        }

        public override Manga? GetOne(int id)
        {
            return _set
                .Include(g => g.Series)
                .Include(g => g.Authors)
                .Include(g=> g.Genres)
                .FirstOrDefault(g => g.Id == id);
        }
        public List<Manga> GetAllForAdmin(int page , int limit , string? name, string? isbn)
        {
            IQueryable<Manga> query = _set.AsQueryable();

            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(g => g.Series.Name.ToUpper().Contains(name.ToUpper()));

            if (!string.IsNullOrWhiteSpace(isbn))
                query = query.Where(g => g.ISBN.ToUpper().Contains(isbn.ToUpper()));

           return query
                .Include(g => g.Series)
                .OrderBy(g => g.Series.Name)
                .Skip((page - 1) * limit)
                .Take(limit)
                .ToList();
        }

        public List<Manga> GetAll(int page,string? author, string? genre, string? series)
        {
            IQueryable<Manga> query = _set.AsQueryable();

            if (!string.IsNullOrWhiteSpace(author))
                query = query.Where(m =>
                    m.Authors.Any(a => a.Name.Contains(author)));

            if (!string.IsNullOrWhiteSpace(genre))
                query = query.Where(m =>
                    m.Genres.Any(g => g.Name.Contains(genre)));

            if (!string.IsNullOrWhiteSpace(series))
                query = query.Where(m =>m.Series.Name.Contains(series));
            return query
                .Include(m => m.Authors)
                .Include(m => m.Genres)
                .Include(m => m.Series)
                .OrderBy(m => m.Id)
                .Where(g => g.Active)
                .Skip((page - 1) * 20)
                .Take(20)
                .ToList();
        }

        public int GetCountAdmin(string? name , string?isbn)
        {
            IQueryable<Manga> query = _set.AsQueryable();

            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(g => g.Series.Name.ToUpper().Contains(name.ToUpper()));

            if (!string.IsNullOrWhiteSpace(isbn))
                query = query.Where(g => g.ISBN.ToUpper().Contains(isbn.ToUpper()));

            return query.Count();
        }
    }
}
