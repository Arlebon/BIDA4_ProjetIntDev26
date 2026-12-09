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

        public List<Goodie> GetAll(int page, string? filter)
        {
            IQueryable<Goodie> query = _set.AsQueryable();

            if(!string.IsNullOrWhiteSpace(filter))
                query = query.Where(g => g.Name.Contains(filter));

            return query.Include(g => g.Type)
                .Where(g => g.Active)
                .Skip((page - 1) * 20)
                .Take(20)
                .ToList();
        }
    }
}
