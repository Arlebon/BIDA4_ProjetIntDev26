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

       /* public Order GetOneOrder(int orderid)
        {
            return _set.Where(o => o.Id == orderid);
        }*/

        public List<Order> GetAllUserOrder(int userid)
        {
            return _set.Where (o => o.User.Id == userid).ToList();
        }
    }
}
