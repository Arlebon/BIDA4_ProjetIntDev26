using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using PIDJunior.DL.Entities;

namespace PIDJunior.DAL.Database.Configs
{
    public class AuthorConfig : IEntityTypeConfiguration<Author>
    {
        public void Configure(EntityTypeBuilder<Author> builder)
        {
            builder.ToTable("Author");

            builder.HasKey(a => a.Id)
                .HasName("PK_Author");
            builder.Property(a => a.Id)
                .ValueGeneratedOnAdd();

            builder.HasIndex(a => a.Name)
                .IsUnique();
            builder.Property(a => a.Name)
                .IsRequired()
                .HasMaxLength(100);
        }
    }
}
