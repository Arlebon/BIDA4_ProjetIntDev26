using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PIDJunior.DL.Entities;

namespace PIDJunior.DAL.Database.Configs
{
    public class OrderConfig : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.ToTable("Order");

            builder.HasKey(o => o.Id)
                .HasName("PK_Order");
            builder.Property(o => o.Id)
                .ValueGeneratedOnAdd();

            builder.Property(m => m.TotalPrice)
                .IsRequired();

            builder.Property(m => m.DeliveryDate)
                .IsRequired();

            builder.Property(m => m.OrderStatus)
                .IsRequired();

            builder.Property(m => m.OrderDate)
                .IsRequired();

            builder.Property(m => m.CustomerFirstName)
                .IsRequired();

            builder.Property(m => m.CustomerLastName)
                .IsRequired();

            builder.Property(m => m.CustomerPhoneNumber)
                .IsRequired();

            builder.HasOne(o => o.User)
                .WithMany()
                .IsRequired();

            builder.HasMany(o => o.OrderProducts)
                .WithOne()
                .HasForeignKey(o => o.OrderId)
                .IsRequired();

            builder.HasOne(o => o.Address)
                .WithMany()
                .IsRequired();
        }
    }
}
