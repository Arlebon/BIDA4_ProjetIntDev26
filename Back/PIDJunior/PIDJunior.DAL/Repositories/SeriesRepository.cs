using System;
using System.Collections.Generic;
using System.Text;
using EntityToolbox;
using Microsoft.EntityFrameworkCore;
using PIDJunior.DAL.Database;
using PIDJunior.DL.Entities;

namespace PIDJunior.DAL.Repositories
{
    public class SeriesRepository : BaseRepository<Series>
    {
        public SeriesRepository(PIDJuniorContext context) : base(context) { }

        public bool ExistByName(Series series)
        { return _set.Any(x => x.Name == series.Name); }

        public List<Series> GetAll(string? filter)
        {
            IQueryable<Series> query = _set.AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter))
                query = query.Where(gt => gt.Name.ToUpper().Contains(filter.ToUpper()));

            return query.OrderBy(gt => gt.Name).Take(10).ToList();
        }
    }
}

