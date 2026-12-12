using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PIDJunior.DL.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace PIDJunior.DAL.Database.Configs
{
    public class ShoppingCartConfig : IEntityTypeConfiguration<ShoppingCart>
    {
        public void Configure(EntityTypeBuilder<ShoppingCart> builder)
        {
            builder.ToTable("ShoppingCart");

            builder.HasKey(sc => sc.Id)
                .HasName("PK_ShoppingCart");
            builder.Property(sc => sc.Id)
                .ValueGeneratedOnAdd();

            builder.HasOne(sc => sc.User)
                .WithOne()
                .HasForeignKey<ShoppingCart>("UserId")
                .IsRequired();

            builder.HasMany(sc => sc.Products)
                .WithOne()
                .HasForeignKey(scp => scp.ShoppingCartId)
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();

            builder.Property(sc => sc.LastModifiedDate)
                .IsRequired();
        }
    }
}
