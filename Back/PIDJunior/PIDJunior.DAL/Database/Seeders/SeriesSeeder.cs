using System;
using System.Collections.Generic;
using System.Linq;
using PIDJunior.DAL.Repositories;
using PIDJunior.DL.Entities;

namespace PIDJunior.DAL.Database.Seeders
{
    public class SeriesSeeder
    {
        private readonly SeriesRepository _seriesRepository;

        public SeriesSeeder(SeriesRepository seriesRepository)
        {
            _seriesRepository = seriesRepository;
        }

        public void Seed()
        {
            if (_seriesRepository.GetAll().Any())
                return;

            List<Series> series = new List<Series>()
            {
                CreationSeries("One Piece"),
                CreationSeries("Naruto"),
                CreationSeries("Dragon Ball"),
                CreationSeries("Bleach"),
                CreationSeries("Attack on Titan"),
                CreationSeries("Hunter x Hunter"),
                CreationSeries("Slam Dunk"),
                CreationSeries("Monster"),
                CreationSeries("Inuyasha"),
                CreationSeries("Fullmetal Alchemist"),
                CreationSeries("Jujutsu Kaisen"),
                CreationSeries("Demon Slayer"),
                CreationSeries("My Hero Academia"),
                CreationSeries("Fairy Tail"),
                CreationSeries("Berserk"),
                CreationSeries("Uzumaki"),
                CreationSeries("Death Note"),
                CreationSeries("Bakuman"),
                CreationSeries("Tokyo Ghoul"),
                CreationSeries("Eyeshield 21"),
                CreationSeries("One Punch Man"),
                CreationSeries("Cardcaptor Sakura"),
                CreationSeries("Vinland Saga"),
                CreationSeries("Astro Boy"),
                CreationSeries("Detective Conan"),
                CreationSeries("JoJo's Bizarre Adventure"),
                CreationSeries("Beastars"),
                CreationSeries("The Climber"),
                CreationSeries("Kaguya-sama: Love is War"),
                CreationSeries("Doraemon")
            };

            _seriesRepository.Add(series);
        }

        private Series CreationSeries(string name)
        {
            return new Series()
            {
                Name = name,
            };
        }
    }
}