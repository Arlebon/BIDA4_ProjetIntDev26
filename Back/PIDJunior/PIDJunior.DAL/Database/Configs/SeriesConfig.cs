using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PIDJunior.DL.Entities;

namespace PIDJunior.DAL.Database.Configs
{
    public class SeriesConfig : IEntityTypeConfiguration<Series>
    {
        public void Configure(EntityTypeBuilder<Series> builder)
        {
            builder.ToTable("Series");

            builder.HasKey(s => s.Id)
                .HasName("PK_Series");
            builder.Property(s => s.Id)
                .ValueGeneratedOnAdd();

            builder.HasIndex(s => s.Name)
                .IsUnique();
            builder.Property(s => s.Name)
                .IsRequired()
                .HasMaxLength(100);
        }
    }
}
