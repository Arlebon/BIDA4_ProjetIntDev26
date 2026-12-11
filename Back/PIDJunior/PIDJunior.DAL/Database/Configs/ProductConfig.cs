using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PIDJunior.DL.Entities;

namespace PIDJunior.DAL.Database.Configs
{
    public class ProductConfig : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.ToTable("Product");

            builder.HasKey(u => u.Id);
            builder.Property(u => u.Id)
                .ValueGeneratedOnAdd();

            builder.Property(u => u.PriceExVAT)
                .IsRequired();

            builder.Property(u => u.PriceVAT)
                .IsRequired();

            builder.Property(u => u.Quantity)
                .IsRequired();

            builder.Property(u => u.Active)
                .HasDefaultValue(true);

            builder.Property(u => u.ImagePath)
                .IsRequired()
                .HasMaxLength(255);

            builder.Property(u => u.ReleaseDate)
                .IsRequired()
                .HasDefaultValueSql("CURRENT_DATE");
        }
    }
}

