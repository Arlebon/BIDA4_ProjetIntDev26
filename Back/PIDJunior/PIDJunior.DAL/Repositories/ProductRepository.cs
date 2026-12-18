using System;
using System.Collections.Generic;
using System.Text;
using EntityToolbox;
using Microsoft.EntityFrameworkCore;
using PIDJunior.DAL.Database;
using PIDJunior.DL.Entities;

namespace PIDJunior.DAL.Repositories
{
    public class ProductRepository : BaseRepository<Product>
    {
        public ProductRepository(PIDJuniorContext context) : base(context) { }

        public List<Product> GetAllForAdmin(int page, int limit, string? name, string? ean)
        {
            IQueryable<Product> query = _set.AsQueryable();

            if (!string.IsNullOrWhiteSpace(name))
            {
                string searchName = name.ToUpper();

                query = query.Where(p =>
                    (p is Manga && ((Manga)p).Series != null &&
                     ((Manga)p).Series.Name != null &&
                     ((Manga)p).Series.Name.ToUpper().Contains(searchName)) ||

                    (p is Goodie &&
                     ((Goodie)p).Name != null &&
                     ((Goodie)p).Name.ToUpper().Contains(searchName))
                );
            }

            if (!string.IsNullOrWhiteSpace(ean))
            {
                string searchEan = ean.ToUpper();

                query = query.Where(p =>
                    (p is Manga && ((Manga)p).ISBN != null &&
                     ((Manga)p).ISBN.ToUpper().Contains(searchEan)) ||

                    (p is Goodie && ((Goodie)p).EAN != null &&
                     ((Goodie)p).EAN.ToUpper().Contains(searchEan))
                );
            }
            return query
                .Include(p => ((Manga)p).Series)
                .OrderBy(p =>
                    p is Manga
                        ? ((Manga)p).Series.Name
                        : ((Goodie)p).Name)
                .Skip((page - 1) * limit)
                .Take(limit)
                .ToList();
        }

        public int GetCount(string? name, string? ean)
        {
            IQueryable<Product> query = _set.AsQueryable();

            var mangas = query.OfType<Manga>();

            if (!string.IsNullOrWhiteSpace(name))
            {
                string searchName = name.ToUpper();
                mangas = mangas.Where(m =>
                    m.Series != null &&
                    m.Series.Name.ToUpper().Contains(searchName));
            }

            if (!string.IsNullOrWhiteSpace(ean))
            {
                string searchEan = ean.ToUpper();
                mangas = mangas.Where(m =>
                    m.ISBN.ToUpper().Contains(searchEan));
            }

            var goodies = query.OfType<Goodie>();

            if (!string.IsNullOrWhiteSpace(name))
            {
                string searchName = name.ToUpper();
                goodies = goodies.Where(g =>
                    g.Name.ToUpper().Contains(searchName));
            }
            if (!string.IsNullOrWhiteSpace(ean))
            {
                string searchEan = ean.ToUpper();
                goodies = goodies.Where(g =>
                    g.EAN.ToUpper().Contains(searchEan));
            }
            return mangas.Count() + goodies.Count();
        }
    }
}
