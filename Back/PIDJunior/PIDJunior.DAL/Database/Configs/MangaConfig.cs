using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PIDJunior.DL.Entities;

namespace PIDJunior.DAL.Database.Configs
{
    internal class MangaConfig : IEntityTypeConfiguration<Manga>
    {
        public void Configure(EntityTypeBuilder<Manga> builder)
        {
            builder.ToTable("Manga");

            builder.HasKey(m => m.Id)
                .HasName("PK_Manga");
            builder.Property(m => m.Id)
                .ValueGeneratedOnAdd();

            builder.Property(m => m.ISBN)
                .IsRequired()
                .HasMaxLength(13);

            builder.Property(m => m.Volume)
                .IsRequired()
                .HasMaxLength(3);

            builder.Property(m => m.SeriesFinished)
                .IsRequired();

            builder.HasOne(m => m.Series)
                .WithMany()
                .HasForeignKey("SeriesId")
                .IsRequired();

            builder.HasMany(m => m.Authors)
                .WithMany()
                .UsingEntity(m_a =>
                {
                    m_a.ToTable("Manga_Author");
                    m_a.Property("AuthorsId").HasColumnName("AuthorId");
                    m_a.Property("MangaId").HasColumnName("MangaId");
                });

            builder.HasMany(m => m.Genres)
                .WithMany()
                .UsingEntity(m_g => 
                {
                    m_g.ToTable("Manga_Genre");
                    m_g.Property("GenresId").HasColumnName("GenreId");
                    m_g.Property("MangaId").HasColumnName("MangaId");
                });
        }
    }
}
