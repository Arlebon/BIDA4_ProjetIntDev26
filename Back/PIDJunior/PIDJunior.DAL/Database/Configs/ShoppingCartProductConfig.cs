using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PIDJunior.DL.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace PIDJunior.DAL.Database.Configs
{
    public class ShoppingCartProductConfig : IEntityTypeConfiguration<ShoppingCartProduct>
    {
        public void Configure(EntityTypeBuilder<ShoppingCartProduct> builder)
        {
            builder.ToTable("ShoppingCart_Product");

            builder.HasKey(scp => new { scp.ShoppingCartId, scp.ProductId })
                .HasName("PK_ShoppingCart_Product");

            builder.HasOne(scp => scp.Product)
                .WithMany()
                .HasForeignKey(scp => scp.ProductId)
                .IsRequired();

            builder.Property(scp => scp.Quantity)
                .IsRequired();
        }
    }
}
