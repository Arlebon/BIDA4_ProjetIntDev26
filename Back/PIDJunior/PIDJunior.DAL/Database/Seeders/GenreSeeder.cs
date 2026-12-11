using System;
using System.Collections.Generic;
using System.Linq;
using PIDJunior.DAL.Repositories;
using PIDJunior.DL.Entities;

namespace PIDJunior.DAL.Database.Seeders
{
    public class GenreSeeder
    {
        private readonly GenreRepository _genreRepository;

        public GenreSeeder(GenreRepository genreRepository)
        {
            _genreRepository = genreRepository;
        }

        public void Seed()
        {
            if (_genreRepository.GetAll().Any())
                return;

            List<Genre> genres = new List<Genre>()
            {
                CreationGenre("Shonen"),
                CreationGenre("Shojo"),
                CreationGenre("Seinen"),
                CreationGenre("Josei"),
                CreationGenre("Kodomo"),
                CreationGenre("Action"),
                CreationGenre("Aventure"),
                CreationGenre("Comédie"),
                CreationGenre("Romance"),
                CreationGenre("Drame"),
                CreationGenre("Fantaisie"),
                CreationGenre("Science-fiction"),
                CreationGenre("Horreur"),
                CreationGenre("Mystère"),
                CreationGenre("Thriller"),
                CreationGenre("Psychologique"),
                CreationGenre("Sport"),
                CreationGenre("Arts martiaux"),
                CreationGenre("Surnaturel"),
                CreationGenre("Surnaturel / Paranormal"),
                CreationGenre("Historique"),
                CreationGenre("Mecha"),
                CreationGenre("Slice of Life"),
                CreationGenre("Musique"),
                CreationGenre("Cuisine"),
                CreationGenre("École"),
                CreationGenre("Isekai"),
                CreationGenre("Cyberpunk"),
                CreationGenre("Post-apocalyptique"),
                CreationGenre("Survie")
            };

            _genreRepository.Add(genres);
        }

        private Genre CreationGenre(string name)
        {
            return new Genre()
            {
                Name = name,
            };
        }
    }
}