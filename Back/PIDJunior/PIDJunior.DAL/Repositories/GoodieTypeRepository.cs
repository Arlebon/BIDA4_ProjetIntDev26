using EntityToolbox;
using PIDJunior.DAL.Database;
using PIDJunior.DL.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace PIDJunior.DAL.Repositories
{
    public class GoodieTypeRepository: BaseRepository<GoodieType>
    {
        public GoodieTypeRepository(PIDJuniorContext context): base(context) { }

        public bool ExistByName(string name)
        {
            return _set.Any(gt => gt.Name == name);
        }

        public List<GoodieType> GetAll(string? filter)
        {
            IQueryable<GoodieType> query = _set.AsQueryable();

            if(!string.IsNullOrWhiteSpace(filter))
                query = query.Where(gt => gt.Name.ToUpper().Contains(filter.ToUpper()));

            return query.OrderBy(gt => gt.Name).Take(10).ToList();
        }
    }
}
