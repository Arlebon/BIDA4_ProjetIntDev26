using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;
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
        public List<Manga> GetAllForAdminProduct(int page , int limit , string? series, string? isbn , string?volume, bool active)
        {
            IQueryable<Manga> query = _set.AsQueryable();

            if (!string.IsNullOrWhiteSpace(series))
                query = query.Where(g => g.Series.Name.ToUpper().Contains(series.ToUpper()));

            if (!string.IsNullOrWhiteSpace(isbn))
                query = query.Where(g => g.ISBN.ToUpper().Contains(isbn.ToUpper()));

            if (!string.IsNullOrWhiteSpace(volume))
                query = query.Where(m => m.Volume.Contains(volume));

            return query
                .Include(g => g.Series)
                .Include(g=> g.Authors)
                .Include (g=> g.Genres)
                .Where (g =>g.Active == active)
                .OrderBy(g => g.Series.Name)
                .Skip((page - 1) * limit)
                .Take(limit)
                .ToList();
        }

        public List<Manga> GetAll(int page,int limit ,string? author,string?isbn, string? genre,string?series,string?volume , bool active)
        {
            IQueryable<Manga> query = _set.AsQueryable();

            if (!string.IsNullOrWhiteSpace(author))
                query = query.Where(m =>
                    m.Authors.Any(a => a.Name.ToUpper().Contains(author.ToUpper())));

            if (!string.IsNullOrWhiteSpace(genre))
                query = query.Where(m =>
                    m.Genres.Any(g => g.Name.ToUpper().Contains(genre.ToUpper())));

            if (!string.IsNullOrWhiteSpace(series))
                query = query.Where(m =>m.Series.Name.ToUpper().Contains(series.ToUpper()));

            if (!string.IsNullOrWhiteSpace(volume))
                query = query.Where(m => m.Volume.Contains(volume));

            if (!string.IsNullOrWhiteSpace(isbn))
                query = query.Where(m => m.ISBN.ToUpper().Contains(isbn.ToUpper()));

            return query
                .Include(m => m.Authors)
                .Include(m => m.Genres)
                .Include(m => m.Series)
                .OrderBy(m => m.Id)
                .Where(g => g.Active == active)
                .Skip((page - 1) * limit)
                .Take(limit)
                .ToList();
        }

        public int GetCount(string? author, string? isbn, string? genre, string? series, string? volume, bool active)
        {
            IQueryable<Manga> query = _set.AsQueryable();
            if (!string.IsNullOrWhiteSpace(series))
                query = query.Where(g => g.Series.Name.ToUpper().Contains(series.ToUpper()));

            if (!string.IsNullOrWhiteSpace(isbn))
                query = query.Where(g => g.ISBN.ToUpper().Contains(isbn.ToUpper()));

            if (!string.IsNullOrWhiteSpace(author))
                query = query.Where(m =>
                    m.Authors.Any(a => a.Name.ToUpper().Contains(author.ToUpper())));

            if (!string.IsNullOrWhiteSpace(genre))
                query = query.Where(m =>
                    m.Genres.Any(g => g.Name.ToUpper().Contains(genre.ToUpper())));

            if (!string.IsNullOrWhiteSpace(volume))
                query = query.Where(g => g.Volume.ToUpper().Contains(volume.ToUpper()));

            query = query.Where(g => g.Active == active);
            return query.Count();
        }
        public int GetCountAdmin(string? name , string?isbn,string? volume, bool active)
        {
            IQueryable<Manga> query = _set.AsQueryable();
            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(g => g.Series.Name.ToUpper().Contains(name.ToUpper()));

            if (!string.IsNullOrWhiteSpace(isbn))
                query = query.Where(g => g.ISBN.ToUpper().Contains(isbn.ToUpper()));

            if (!string.IsNullOrWhiteSpace(volume))
                query = query.Where(g => g.Volume.ToUpper().Contains(volume.ToUpper()));

            query = query.Where(g => g.Active == active);
            return query.Count();
        }
        public List<Manga> GetMangaCarrousel()
        {
            DateOnly dateLimit = DateOnly.FromDateTime(DateTime.Now.AddDays(-30));

            IQueryable<Manga> query = _set
                .Where(m => m.Active);

            var newManga = query
                .Where(m => m.ReleaseDate >= dateLimit)
                .OrderByDescending(m => m.ReleaseDate);

            if (newManga.Take(5).Count() < 5)
            {
                return query
                    .OrderByDescending(m => m.ReleaseDate)
                    .Take(5)
                    .Include(m => m.Series)
                    .Include(m => m.Authors)
                    .Include(m => m.Genres)
                    .ToList();
            }
            return newManga
                .Include(m => m.Series)
                .Include(m => m.Authors)
                .Include(m => m.Genres)
                .ToList();
        }

    }

}
