using Microsoft.EntityFrameworkCore;
using PIDJunior.DAL.Database.Configs;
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

        public DbSet<Product> Products { get; set; }

        public DbSet<Author> Authors { get; set; }

        public DbSet<Genre> Genres { get; set; }

        public DbSet<Series> Series { get; set; }

        public DbSet<Manga> Mangas { get; set; }   

        public DbSet<GoodieType> GoodieTypes { get; set; }

        public DbSet<Goodie> Goodies { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(PIDJuniorContext).Assembly);

        }
    }
}
