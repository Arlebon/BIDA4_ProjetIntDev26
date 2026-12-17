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

        public List<Goodie> GetAll(int page, int limit, string? filter)
        {
            IQueryable<Goodie> query = _set.AsQueryable();

            if(!string.IsNullOrWhiteSpace(filter))
                query = query.Where(g => g.Name.ToUpper().Contains(filter.ToUpper()));

            return query.Include(g => g.Type)
                .Where(g => g.Active)
                .OrderBy(g => g.Name)
                .Skip((page - 1) * 20)
                .Take(limit)
                .ToList();
        }

        public int GetCount(string? filter)
        {
            return _set.Where(g => g.Name.ToUpper() == filter!.ToUpper()).Count();
        }
    }
}
