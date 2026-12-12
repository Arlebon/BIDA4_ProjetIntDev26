using EntityToolbox;
using Microsoft.EntityFrameworkCore;
using PIDJunior.DAL.Database;
using PIDJunior.DL.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace PIDJunior.DAL.Repositories
{
    public class ShoppingCartRepository : BaseRepository<ShoppingCart>
    {
        public ShoppingCartRepository(PIDJuniorContext context) : base(context) { }

        public ShoppingCart? GetOneByUserId(int userId)
        {
            return _set.Include(sc => sc.Products)
                .ThenInclude(scp => scp.Product)
                .Include(sc => sc.Products)
                .ThenInclude(scp => (scp.Product as Manga)!.Series)
                .FirstOrDefault(sc => sc.User.Id == userId);
        }
    }
}
