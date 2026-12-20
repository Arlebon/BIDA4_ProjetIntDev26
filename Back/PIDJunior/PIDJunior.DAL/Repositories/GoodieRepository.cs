using EntityToolbox;
using Microsoft.EntityFrameworkCore;
using PIDJunior.DAL.Database;
using PIDJunior.DL.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace PIDJunior.DAL.Repositories
{
    public class GoodieRepository: BaseRepository<Goodie>
    {
        public GoodieRepository(PIDJuniorContext context): base(context) { }

        public Goodie? GetOneForAdmin(int id)
        {
            return _set.Include(g => g.Type)
                .FirstOrDefault(g => g.Id == id);
        }

        public List<Goodie> GetAllForAdmin()
        {
            return _set.Include(g => g.Type)
                .ToList();
        }

        public List<Goodie> GetAll(int page, int limit, string? name, string? ean,bool active)
        {
            IQueryable<Goodie> query = _set.AsQueryable();

            if(!string.IsNullOrWhiteSpace(name))
                query = query.Where(g => g.Name.ToUpper().Contains(name.ToUpper()));

            if (!string.IsNullOrWhiteSpace(ean))
                query = query.Where(g => g.EAN.ToUpper().Contains(ean.ToUpper()));

            return query.Include(g => g.Type)
                .Where(g => g.Active == active)
                .OrderBy(g => g.Name)
                .Skip((page - 1) * limit)
                .Take(limit)
                .ToList();
        }

        public int GetCount(string? name, string? ean , bool active)
        {
            IQueryable<Goodie> query = _set.AsQueryable();

            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(g => g.Name.ToUpper().Contains(name.ToUpper()));

            if (!string.IsNullOrWhiteSpace(ean))
                query = query.Where(g => g.EAN.ToUpper().Contains(ean.ToUpper()));
            query = query.Where(g => g.Active == active);

            return query.Count();
        }
    }
}
