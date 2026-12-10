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

            builder.HasIndex(m => m.ISBN)
                .IsUnique();

            builder.Property(m => m.ISBN)
                .IsRequired()
                .HasMaxLength(13)
                .IsFixedLength();

            builder.Property(m => m.Volume)
                .IsRequired()
                .HasMaxLength(3);

            builder.Property(m => m.SeriesFinished)
                .IsRequired();

            builder.Property(m => m.Summary)
                .IsRequired()
                .HasMaxLength(255);

            builder.HasOne(m => m.Series)
                .WithMany()
                .HasForeignKey("SeriesId")
                .IsRequired();

            builder.HasMany(m => m.Authors)
                .WithMany(a => a.Mangas)
                .UsingEntity(j =>
                {
                    j.ToTable("Manga_Author");
                    j.Property("AuthorsId").HasColumnName("AuthorId");
                    j.Property("MangasId").HasColumnName("MangaId");
                });

            builder.HasMany(m => m.Genres)
                .WithMany(g => g.Mangas)
                .UsingEntity(j => 
                {
                    j.ToTable("Manga_Genre");
                    j.Property("GenresId").HasColumnName("GenreId");
                    j.Property("MangasId").HasColumnName("MangaId");
                });
        }
    }
}
