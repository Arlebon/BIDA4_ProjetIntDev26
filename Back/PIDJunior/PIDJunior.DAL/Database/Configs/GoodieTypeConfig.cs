using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PIDJunior.DL.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace PIDJunior.DAL.Database.Configs
{
    public class GoodieTypeConfig : IEntityTypeConfiguration<GoodieType>
    {
        public void Configure(EntityTypeBuilder<GoodieType> builder)
        {
            builder.ToTable("GoodieType");

            builder.HasKey(gt => gt.Id)
                .HasName("PK_GoodieType");
            builder.Property(gt => gt.Id)
                .ValueGeneratedOnAdd();

            builder.HasIndex(gt => gt.Name)
                .IsUnique();
            builder.Property(gt => gt.Name)
                .IsRequired()
                .HasMaxLength(50);
        }
    }
}
