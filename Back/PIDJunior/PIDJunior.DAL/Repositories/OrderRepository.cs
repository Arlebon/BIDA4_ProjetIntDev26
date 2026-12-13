using System;
using System.Collections.Generic;
using System.Text;
using EntityToolbox;
using Microsoft.EntityFrameworkCore;
using PIDJunior.DAL.Database;
using PIDJunior.DL.Entities;

namespace PIDJunior.DAL.Repositories
{
    public class OrderRepository : BaseRepository<Order>
    {
        public OrderRepository(PIDJuniorContext context) : base(context) { }


        public List<Order> GetAllOrderFromUserId(int userid)
        {
            return _set.Where(o => o.User.Id ==  userid).ToList();
        }



        public List<Order> GetAllUserOrder(int userid)
        {
            return _set.Where (o => o.User.Id == userid).ToList();
        }

        public Order? GetOrderById(int orderid)
        {
            return _set
                .Include(o => o.User)
                .Include(o => o.Address)
                .Include(o => o.OrderProducts)
                    .ThenInclude(op => op.Product)
                       .ThenInclude(p => (p as Manga)!.Series)
                .FirstOrDefault(o => o.Id == orderid);
        }
    }
}
