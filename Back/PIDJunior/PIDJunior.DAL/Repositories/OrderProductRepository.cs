using System;
using System.Collections.Generic;
using System.Text;
using EntityToolbox;
using Microsoft.EntityFrameworkCore;
using PIDJunior.DAL.Database;
using PIDJunior.DAL.Database.Configs;
using PIDJunior.DL.Entities;

namespace PIDJunior.DAL.Repositories
{
    public class OrderProductRepository : BaseRepository<OrderProduct>
    {
        public OrderProductRepository(PIDJuniorContext context) : base(context) { }
    }
}
