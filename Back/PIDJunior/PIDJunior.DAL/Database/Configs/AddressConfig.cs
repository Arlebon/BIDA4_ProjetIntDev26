using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PIDJunior.DL.Entities;

namespace PIDJunior.DAL.Database.Configs
{
    public class AddressConfig : IEntityTypeConfiguration<Address>
    {
        public void Configure(EntityTypeBuilder<Address> builder)
        {
            builder.ToTable("Address");

            builder.HasKey(u => u.Id)
                .HasName("PK_Address");
            builder.Property(u => u.Id)
                .ValueGeneratedOnAdd();

            builder.Property(u => u.Street)
                .IsRequired()
                .HasMaxLength(255);

            builder.Property(u => u.Number)
                .IsRequired()
                .HasMaxLength(10);

            builder.Property(u => u.City)
                .IsRequired()
                .HasMaxLength(255);

            builder.Property(u => u.PostalCode)
                .IsRequired()
                 .HasMaxLength(10);

            builder.Property(u => u.PickupPoint)
                .IsRequired();
        }
    }
}
