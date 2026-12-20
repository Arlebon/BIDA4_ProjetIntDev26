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

        public List<Product> GetAllForAdmin(int page, int limit, string? name, string? ean, string? volume, bool active)
        {
            IQueryable<Product> query = _set.AsQueryable();
            query = query.Where(p => p.Active == active);
            if (!string.IsNullOrWhiteSpace(name))
            {
                string searchName = name.ToUpper();

                if (!string.IsNullOrWhiteSpace(volume))
                {
                    string searchVolume = volume.ToUpper();

                    if (searchName.EndsWith(searchVolume))
                    {
                        searchName = searchName
                            .Substring(0, searchName.Length - searchVolume.Length)
                            .Trim();
                    }

                    query = query.Where(p =>
                        (p is Manga && ((Manga)p).Series != null &&
                         ((Manga)p).Series.Name != null &&
                         ((Manga)p).Series.Name.ToUpper().Contains(searchName) &&
                         ((Manga)p).Volume != null &&
                         ((Manga)p).Volume.ToUpper().Contains(searchVolume)) ||

                        (p is Goodie &&
                         ((Goodie)p).Name != null &&
                         ((Goodie)p).Name.ToUpper().Contains(name.ToUpper()))
                    );
                }
                else
                {
                    query = query.Where(p =>
                        (p is Manga && ((Manga)p).Series != null &&
                         ((Manga)p).Series.Name != null &&
                         ((Manga)p).Series.Name.ToUpper().Contains(searchName)) ||

                        (p is Goodie &&
                         ((Goodie)p).Name != null &&
                         ((Goodie)p).Name.ToUpper().Contains(searchName))
                    );
                }
            }
            else if (!string.IsNullOrWhiteSpace(volume))
            {
                string searchVolume = volume.ToUpper();

                query = query.Where(p =>
                    p is Manga &&
                    ((Manga)p).Volume != null &&
                    ((Manga)p).Volume.ToUpper().Contains(searchVolume)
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

        public int GetCount(string? name, string? ean,string? volume)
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
            if (!string.IsNullOrWhiteSpace(volume))
            {
                string searchVolume = volume.ToUpper();
                mangas = mangas.Where(m =>
                    m.Volume.ToUpper().Contains(searchVolume));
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
