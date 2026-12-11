using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PIDJunior.DL.Entities;

namespace PIDJunior.DAL.Database.Configs
{
    public class GenreConfig : IEntityTypeConfiguration<Genre>
    {
        public void Configure(EntityTypeBuilder<Genre> builder)
        {
            builder.ToTable("Genre");

            builder.HasKey(g => g.Id)
                .HasName("PK_Genre");
            builder.Property(g => g.Id)
                .ValueGeneratedOnAdd();

            builder.HasIndex(g => g.Name)
                .IsUnique();
            builder.Property(g => g.Name)
                .IsRequired()
                .HasMaxLength(50);
        }
    }
}
