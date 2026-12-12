using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PIDJunior.DL.Entities;

namespace PIDJunior.DAL.Database.Configs
{
    public class OrderProductConfig : IEntityTypeConfiguration<OrderProduct>
    {
        public void Configure(EntityTypeBuilder<OrderProduct> builder)
        {
            builder.ToTable("Order_Product");

            builder.HasKey(scp => new { scp.OrderId, scp.ProductId })
                .HasName("PK_Order_Product");

            builder.HasOne(scp => scp.Product)
                .WithMany()
                .HasForeignKey(scp => scp.ProductId)
                .IsRequired();

            builder.Property(scp => scp.Quantity)
                .IsRequired();

            builder.Property(scp => scp.PriceVATAtOrder)
                .IsRequired();
        }
    }
}
