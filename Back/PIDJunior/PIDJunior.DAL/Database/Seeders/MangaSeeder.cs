
using System;
using System.Collections.Generic;
using System.Linq;
using PIDJunior.DAL.Repositories;
using PIDJunior.DL.Entities;

namespace PIDJunior.DAL.Database.Seeders
{
    public class MangaSeeder
    {
        private readonly MangaRepository _mangaRepository;
        private readonly AuthorRepository _authorRepository;
        private readonly SeriesRepository _seriesRepository;
        private readonly GenreRepository _genreRepository;

        public MangaSeeder(
            MangaRepository mangaRepository,
            AuthorRepository authorRepository,
            SeriesRepository seriesRepository,
            GenreRepository genreRepository)
        {
            _mangaRepository = mangaRepository;
            _authorRepository = authorRepository;
            _seriesRepository = seriesRepository;
            _genreRepository = genreRepository;
        }

        public void Seed()
        {
            if (_mangaRepository.GetAll().Any())
                return;

            var authors = _authorRepository.GetAll().ToList();
            var genres = _genreRepository.GetAll().ToList();
            var series = _seriesRepository.GetAll().ToList();

            List<Manga> mangas = new List<Manga>();

            AddVolumes(mangas, authors, genres, series,
                "One Piece",
                "Monkey D. Luffy part à la recherche du légendaire trésor One Piece pour devenir le roi des pirates.",
                new[] { "Eiichiro Oda" },
                new[] { "Shonen", "Action", "Aventure" }, 8.50m, 12);

            AddVolumes(mangas, authors, genres, series,
                "Naruto",
                "Naruto Uzumaki rêve de devenir Hokage et cherche à faire reconnaître sa valeur par son village.",
                new[] { "Masashi Kishimoto" },
                new[] { "Shonen", "Action", "Arts martiaux" }, 7.90m, 8);

            AddVolumes(mangas, authors, genres, series,
                "Dragon Ball",
                "Son Goku parcourt le monde à la recherche des Dragon Balls et rencontre de nombreux adversaires.",
                new[] { "Akira Toriyama" },
                new[] { "Shonen", "Action", "Fantaisie" }, 7.50m, 10);

            AddVolumes(mangas, authors, genres, series,
                "Bleach",
                "Ichigo Kurosaki devient un Shinigami et doit protéger les humains contre les esprits maléfiques.",
                new[] { "Tite Kubo" },
                new[] { "Shonen", "Action", "Surnaturel" }, 8.00m, 6);

            AddVolumes(mangas, authors, genres, series,
                "Attack on Titan",
                "Dans un monde menacé par des titans, l'humanité tente de survivre derrière d'immenses murailles.",
                new[] { "Hajime Isayama" },
                new[] { "Shonen", "Action", "Horreur" }, 8.90m, 9);

            AddVolumes(mangas, authors, genres, series,
                "Hunter x Hunter",
                "Gon Freecss part à la recherche de son père et décide de devenir Hunter.",
                new[] { "Yoshihiro Togashi" },
                new[] { "Shonen", "Aventure", "Fantaisie" }, 8.00m, 7);

            AddVolumes(mangas, authors, genres, series,
                "Slam Dunk",
                "Hanamichi Sakuragi découvre le basketball et rejoint l'équipe de son lycée.",
                new[] { "Takehiko Inoue" },
                new[] { "Sport", "Drame", "Comédie" }, 7.90m, 5);

            AddVolumes(mangas, authors, genres, series,
                "Monster",
                "Le docteur Kenzo Tenma se retrouve impliqué dans une enquête autour d'un dangereux criminel.",
                new[] { "Naoki Urasawa" },
                new[] { "Seinen", "Mystère", "Thriller" }, 9.50m, 4);

            AddVolumes(mangas, authors, genres, series,
                "Inuyasha",
                "Inuyasha et Kagome partent à la recherche des fragments de la perle de Shikon.",
                new[] { "Rumiko Takahashi" },
                new[] { "Shonen", "Aventure", "Romance" }, 8.00m, 6);

            AddVolumes(mangas, authors, genres, series,
                "Fullmetal Alchemist",
                "Deux frères alchimistes cherchent la pierre philosophale pour retrouver leurs corps.",
                new[] { "Hiromu Arakawa" },
                new[] { "Shonen", "Action", "Fantaisie" }, 8.50m, 11);

            AddVolumes(mangas, authors, genres, series,
                "Jujutsu Kaisen",
                "Yuji Itadori rejoint une école d'exorcisme après avoir avalé un objet maudit.",
                new[] { "Gege Akutami" },
                new[] { "Shonen", "Action", "Surnaturel" }, 8.00m, 8);

            AddVolumes(mangas, authors, genres, series,
                "Demon Slayer",
                "Tanjiro devient pourfendeur de démons afin de sauver sa sœur transformée en démon.",
                new[] { "Koyoharu Gotouge" },
                new[] { "Shonen", "Action", "Fantaisie" }, 7.90m, 7);

            AddVolumes(mangas, authors, genres, series,
                "My Hero Academia",
                "Dans un monde où les super-pouvoirs sont courants, Izuku Midoriya rêve de devenir un héros.",
                new[] { "Kohei Horikoshi" },
                new[] { "Shonen", "Action", "Science-fiction" }, 8.00m, 10);

            AddVolumes(mangas, authors, genres, series,
                "Fairy Tail",
                "Lucy rejoint la guilde Fairy Tail et accompagne Natsu dans ses nombreuses aventures.",
                new[] { "Hiro Mashima" },
                new[] { "Shonen", "Aventure", "Fantaisie" }, 7.90m, 6);

            AddVolumes(mangas, authors, genres, series,
                "Berserk",
                "Guts, un guerrier solitaire, lutte pour survivre dans un monde sombre et violent.",
                new[] { "Kentaro Miura" },
                new[] { "Seinen", "Action", "Horreur" }, 10.00m, 5);

            AddVolumes(mangas, authors, genres, series,
                "Uzumaki",
                "Une ville entière est progressivement victime d'une étrange malédiction liée aux spirales.",
                new[] { "Junji Ito" },
                new[] { "Seinen", "Horreur", "Psychologique" }, 9.50m, 3);

            AddVolumes(mangas, authors, genres, series,
                "Death Note",
                "Light Yagami découvre un carnet capable de tuer toute personne dont le nom y est inscrit.",
                new[] { "Tsugumi Ohba", "Takeshi Obata" },
                new[] { "Shonen", "Mystère", "Psychologique" }, 8.50m, 6);

            AddVolumes(mangas, authors, genres, series,
                "Bakuman",
                "Deux adolescents décident de devenir mangakas et tentent de faire publier leur propre manga.",
                new[] { "Tsugumi Ohba", "Takeshi Obata" },
                new[] { "Shonen", "Drame", "Romance" }, 8.00m, 4);

            AddVolumes(mangas, authors, genres, series,
                "Tokyo Ghoul",
                "Ken Kaneki devient un hybride humain-goule et doit apprendre à vivre dans un monde dangereux.",
                new[] { "Sui Ishida" },
                new[] { "Seinen", "Horreur", "Drame" }, 9.00m, 8);

            AddVolumes(mangas, authors, genres, series,
                "Eyeshield 21",
                "Un jeune lycéen rejoint une équipe de football américain et découvre les exigences de ce sport.",
                new[] { "Yusuke Murata" },
                new[] { "Shonen", "Sport", "Comédie" }, 8.00m, 3);

            AddVolumes(mangas, authors, genres, series,
                "One Punch Man",
                "Saitama est un héros capable de vaincre ses ennemis en un seul coup de poing.",
                new[] { "ONE", "Yusuke Murata" },
                new[] { "Seinen", "Action", "Comédie" }, 8.50m, 9);

            AddVolumes(mangas, authors, genres, series,
                "Cardcaptor Sakura",
                "Sakura découvre des cartes magiques et doit les retrouver pour empêcher des catastrophes.",
                new[] { "CLAMP" },
                new[] { "Shojo", "Fantaisie", "Aventure" }, 7.90m, 4);

            AddVolumes(mangas, authors, genres, series,
                "Vinland Saga",
                "Thorfinn grandit dans un monde de Vikings et cherche à accomplir sa quête de vengeance.",
                new[] { "Makoto Yukimura" },
                new[] { "Seinen", "Historique", "Action" }, 9.00m, 7);

            AddVolumes(mangas, authors, genres, series,
                "Astro Boy",
                "Astro, un robot doté d'émotions humaines, protège les humains et lutte contre les injustices.",
                new[] { "Osamu Tezuka" },
                new[] { "Shonen", "Science-fiction", "Aventure" }, 7.50m, 3);

            AddVolumes(mangas, authors, genres, series,
                "Detective Conan",
                "Le détective Shinichi Kudo, transformé en enfant, continue de résoudre des enquêtes mystérieuses.",
                new[] { "Gosho Aoyama" },
                new[] { "Shonen", "Mystère", "Thriller" }, 7.90m, 10);

            AddVolumes(mangas, authors, genres, series,
                "JoJo's Bizarre Adventure",
                "La famille Joestar affronte différentes menaces surnaturelles à travers plusieurs générations.",
                new[] { "Hirohiko Araki" },
                new[] { "Shonen", "Action", "Surnaturel" }, 8.90m, 5);

            AddVolumes(mangas, authors, genres, series,
                "Beastars",
                "Dans un monde peuplé d'animaux anthropomorphes, Legoshi tente de comprendre ses sentiments.",
                new[] { "Paru Itagaki" },
                new[] { "Seinen", "Drame", "Romance" }, 8.50m, 6);

            AddVolumes(mangas, authors, genres, series,
                "The Climber",
                "Un jeune alpiniste passionné d'escalade cherche à repousser ses limites en montagne.",
                new[] { "Shinichi Sakamoto" },
                new[] { "Seinen", "Sport", "Psychologique" }, 9.00m, 3);

            AddVolumes(mangas, authors, genres, series,
                "Kaguya-sama: Love is War",
                "Deux étudiants amoureux refusent d'avouer leurs sentiments et cherchent à faire craquer l'autre.",
                new[] { "Aka Akasaka" },
                new[] { "Seinen", "Romance", "Comédie" }, 8.00m, 8);

            AddVolumes(mangas, authors, genres, series,
                "Doraemon",
                "Un chat robot venu du futur aide Nobita grâce à ses gadgets extraordinaires.",
                new[] { "Fujiko F. Fujio" },
                new[] { "Kodomo", "Comédie", "Science-fiction" }, 7.50m, 4);

            _mangaRepository.Add(mangas);
        }

        private void AddVolumes(
            List<Manga> mangas,
            List<Author> authors,
            List<Genre> genres,
            List<Series> series,
            string seriesName,
            string summary,
            string[] authorNames,
            string[] genreNames,
            decimal price,
            int numberOfVolumes)
        {
            var selectedAuthors = authorNames
                .Select(name => authors.First(a => a.Name == name))
                .ToList();

            var selectedGenres = genreNames
                .Select(name => genres.First(g => g.Name == name))
                .ToList();

            var selectedSeries = series
                .First(s => s.Name == seriesName);

            for (int volume = 1; volume <= numberOfVolumes; volume++)
            {
                mangas.Add(CreateManga(
                    summary,
                    GenerateISBN(mangas.Count + 1),
                    price,
                    5 + (volume * 3),
                    volume,
                    selectedAuthors,
                    selectedGenres,
                    selectedSeries
                ));
            }
        }

        private Manga CreateManga(
            string summary,
            string isbn,
            decimal priceExVAT,
            int quantity,
            int volume,
            List<Author> authors,
            List<Genre> genres,
            Series series)
        {
            return new Manga()
            {
                Summary = summary,
                ISBN = isbn,
                PriceExVAT = priceExVAT,
                PriceVAT = Math.Round(priceExVAT * 1.21m, 2),
                Quantity = quantity,
                StockAlert = 5,
                DiscountValue = null,
                Active = true,
                ImagePath = "",

                Volume = volume.ToString(),
                Authors = authors,
                Genres = genres,
                Series = series
            };
        }

        private string GenerateISBN(int number)
        {
            string isbn = "978000000" + number.ToString("000");

            int sum = 0;

            for (int i = 0; i < 12; i++)
            {
                sum += (isbn[i] - '0') * (i % 2 == 0 ? 1 : 3);
            }

            int checkDigit = (10 - (sum % 10)) % 10;

            return isbn + checkDigit;
        }
    }
}
