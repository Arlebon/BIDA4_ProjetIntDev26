using Microsoft.EntityFrameworkCore;
using PIDJunior.DL.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace PIDJunior.DAL.Database
{
    public class PIDJuniorContext: DbContext
    {
        public PIDJuniorContext(DbContextOptions<PIDJuniorContext> options): base(options) { }

        public DbSet<User> Users { get; set; }

        public DbSet<Address> Addresses { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(PIDJuniorContext).Assembly);
        }
    }
}
