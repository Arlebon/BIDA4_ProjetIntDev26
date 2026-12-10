using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PIDJunior.DL.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace PIDJunior.DAL.Database.Configs
{
    public class GoodieConfig : IEntityTypeConfiguration<Goodie>
    {
        public void Configure(EntityTypeBuilder<Goodie> builder)
        {
            builder.ToTable("Goodie");

            builder.Property(g => g.Name)
                .IsRequired()
                .HasMaxLength(255);

            builder.Property(g => g.Description)
                .HasMaxLength(255);

            builder.HasIndex(g => g.EAN)
                .IsUnique();
            builder.Property(g => g.EAN)
                .IsRequired()
                .HasMaxLength(13)
                .IsFixedLength();

            builder.HasOne(g => g.Type)
                .WithMany()
                .HasForeignKey("GoodieTypeId")
                .IsRequired();
        }
    }
}
