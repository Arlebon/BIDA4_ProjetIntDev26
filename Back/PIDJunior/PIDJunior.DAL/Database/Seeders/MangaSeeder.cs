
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

            var mangas = new List<Manga>();

            // ONE PIECE

            var selectedAuthors = authors
                .Where(a => a.Name == "Eiichiro Oda")
                .ToList();

            var selectedGenres = genres
                .Where(g => g.Name == "Shonen"
                         || g.Name == "Action"
                         || g.Name == "Aventure")
                .ToList();

            var selectedSeries = series
                .First(s => s.Name == "One Piece");

            mangas.AddRange(new[]
            {
                CreateManga("9782723433358", new DateOnly(2000, 1, 1),
                    "Luffy rencontre Shanks et décide de devenir le roi des pirates.",
                    1, 8.50m, 8, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("9782723434317", new DateOnly(2000,11,22),
                    "Luffy commence son aventure et rencontre Kobby ainsi que Zoro, un chasseur de pirates.",
                    2, 8.50m, 11, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("9782723434805", new DateOnly(2001,1,10),
                    "Luffy affronte Baggy le clown et découvre les dangers de la piraterie.",
                    3, 8.50m, 14, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("9782723434812", new DateOnly(2001,3,14),
                    "L'équipage découvre le restaurant flottant Baratie et rencontre le cuisinier Sanji.",
                    4, 8.50m, 17, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("9782723434829", new DateOnly(2001,5,23),
                    "Luffy affronte Don Krieg pour protéger le restaurant Baratie.",
                    5, 8.50m, 20, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("9782723435604", new DateOnly(2001,7,3),
                    "Luffy découvre le passé tragique de Nami et décide de l'aider.",
                    6, 8.50m, 23, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("9782723436229", new DateOnly(2001,9,25),
                    "L'équipage se dirige vers Arlong Park pour libérer le village de Nami.",
                    7, 8.50m, 26, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("9782723436236", new DateOnly(2001,11,13),
                    "Luffy affronte Arlong dans un combat décisif pour sauver ses compagnons.",
                    8, 8.50m, 29, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("9782723436243", new DateOnly(2002,2,12),
                    "L'équipage quitte East Blue et entre dans Grand Line.",
                    9, 8.50m, 32, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("9782723492553", new DateOnly(2002,4,5),
                    "Luffy et ses compagnons découvrent Whiskey Peak et ses mystérieux habitants.",
                    10, 8.50m, 35, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("9782723492560", new DateOnly(2002, 6,23),
                    "L'équipage rencontre Vivi et découvre la situation dramatique du royaume d'Alabasta.",
                    11, 8.50m, 38, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("9782723439242", new DateOnly(2002,8,27),
                    "Luffy poursuit sa route vers Alabasta et découvre de nouveaux adversaires.",
                    12, 8.50m, 41, selectedAuthors, selectedGenres, selectedSeries)
            });

            // NARUTO

          /*  selectedAuthors = authors
                .Where(a => a.Name == "Masashi Kishimoto")
                .ToList();

            selectedGenres = genres
                .Where(g => g.Name == "Shonen"
                         || g.Name == "Action"
                         || g.Name == "Arts martiaux")
                .ToList();

            selectedSeries = series
                .First(s => s.Name == "Naruto");

            mangas.AddRange(new[]
            {
                CreateManga("", default,
                    "Naruto échoue à l'examen de l'académie avant de découvrir le pouvoir du multiclonage.",
                    1, 7.90m, 8, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Naruto, Sasuke et Sakura commencent leur mission au pays des Vagues.",
                    2, 7.90m, 11, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "L'équipe de Kakashi affronte Zabuza et découvre la dure réalité du monde ninja.",
                    3, 7.90m, 14, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Naruto et ses compagnons participent à l'examen Chunin.",
                    4, 7.90m, 17, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Les candidats affrontent les épreuves dangereuses de la forêt de la Mort.",
                    5, 7.90m, 20, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Les combats préliminaires de l'examen Chunin mettent les jeunes ninjas à l'épreuve.",
                    6, 7.90m, 23, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Naruto poursuit son entraînement tandis que les rivalités entre ninjas s'intensifient.",
                    7, 7.90m, 26, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Les combats de l'examen Chunin atteignent un tournant décisif.",
                    8, 7.90m, 29, selectedAuthors, selectedGenres, selectedSeries)
            });

            // DRAGON BALL

            selectedAuthors = authors
                .Where(a => a.Name == "Akira Toriyama")
                .ToList();

            selectedGenres = genres
                .Where(g => g.Name == "Shonen"
                         || g.Name == "Action"
                         || g.Name == "Fantaisie")
                .ToList();

            selectedSeries = series
                .First(s => s.Name == "Dragon Ball");

            mangas.AddRange(new[]
            {
                CreateManga("", default,
                    "Son Goku rencontre Bulma et part à la recherche des sept Dragon Balls.",
                    1, 7.50m, 8, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Goku poursuit son aventure et rencontre de nouveaux combattants.",
                    2, 7.50m, 11, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Goku participe à son premier grand tournoi d'arts martiaux.",
                    3, 7.50m, 14, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Le tournoi se poursuit et Goku affronte de puissants adversaires.",
                    4, 7.50m, 17, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Goku découvre de nouvelles menaces liées à la quête des Dragon Balls.",
                    5, 7.50m, 20, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "L'aventure se poursuit avec de nouveaux combats et de nouveaux ennemis.",
                    6, 7.50m, 23, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Goku doit affronter les membres de l'armée du Ruban Rouge.",
                    7, 7.50m, 26, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "La recherche des Dragon Balls entraîne Goku dans de nouvelles aventures.",
                    8, 7.50m, 29, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Goku poursuit son entraînement en vue du prochain tournoi.",
                    9, 7.50m, 32, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Le tournoi des arts martiaux réunit de nouveaux combattants redoutables.",
                    10, 7.50m, 35, selectedAuthors, selectedGenres, selectedSeries)
            });

            // BLEACH

            selectedAuthors = authors
                .Where(a => a.Name == "Tite Kubo")
                .ToList();

            selectedGenres = genres
                .Where(g => g.Name == "Shonen"
                         || g.Name == "Action"
                         || g.Name == "Surnaturel")
                .ToList();

            selectedSeries = series
                .First(s => s.Name == "Bleach");

            mangas.AddRange(new[]
            {
                CreateManga("", default,
                    "Ichigo Kurosaki rencontre Rukia Kuchiki et obtient les pouvoirs d'un Shinigami.",
                    1, 8.00m, 8, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Ichigo apprend à maîtriser ses nouveaux pouvoirs et affronte des Hollows.",
                    2, 8.00m, 11, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Ichigo découvre davantage le monde des Shinigamis et leurs responsabilités.",
                    3, 8.00m, 14, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Rukia est confrontée aux conséquences de ses actes tandis qu'Ichigo poursuit son entraînement.",
                    4, 8.00m, 17, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Ichigo et ses compagnons se préparent à affronter de nouveaux ennemis.",
                    5, 8.00m, 20, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "L'aventure prend une nouvelle dimension avec l'arrivée de puissants Shinigamis.",
                    6, 8.00m, 23, selectedAuthors, selectedGenres, selectedSeries)
            });

            // ATTACK ON TITAN

            selectedAuthors = authors
                .Where(a => a.Name == "Hajime Isayama")
                .ToList();

            selectedGenres = genres
                .Where(g => g.Name == "Shonen"
                         || g.Name == "Action"
                         || g.Name == "Horreur")
                .ToList();

            selectedSeries = series
                .First(s => s.Name == "Attack on Titan");

            mangas.AddRange(new[]
            {
                CreateManga("", default,
                    "Eren assiste à la destruction du mur Maria et décide de rejoindre le bataillon d'exploration.",
                    1, 8.90m, 8, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Eren découvre ses capacités mystérieuses pendant la bataille de Trost.",
                    2, 8.90m, 11, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Les soldats tentent de comprendre le pouvoir de transformation d'Eren.",
                    3, 8.90m, 14, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Le bataillon d'exploration poursuit ses investigations sur les Titans.",
                    4, 8.90m, 17, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Une nouvelle menace apparaît et remet en question les connaissances de l'humanité.",
                    5, 8.90m, 20, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Les soldats affrontent une situation de plus en plus dangereuse hors des murs.",
                    6, 8.90m, 23, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Les mystères entourant les Titans et les murs commencent à s'éclaircir.",
                    7, 8.90m, 26, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Le bataillon d'exploration découvre de nouveaux éléments sur ses ennemis.",
                    8, 8.90m, 29, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Les révélations bouleversent les certitudes des soldats.",
                    9, 8.90m, 32, selectedAuthors, selectedGenres, selectedSeries)
            });

            // HUNTER X HUNTER

            selectedAuthors = authors
                .Where(a => a.Name == "Yoshihiro Togashi")
                .ToList();

            selectedGenres = genres
                .Where(g => g.Name == "Shonen"
                         || g.Name == "Aventure"
                         || g.Name == "Fantaisie")
                .ToList();

            selectedSeries = series
                .First(s => s.Name == "Hunter x Hunter");

            mangas.AddRange(new[]
            {
                CreateManga("", default,
                    "Gon quitte son île natale pour passer l'examen Hunter et retrouver son père.",
                    1, 8.00m, 8, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Gon rencontre de nouveaux candidats et poursuit les épreuves de l'examen Hunter.",
                    2, 8.00m, 11, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Les candidats affrontent des épreuves toujours plus difficiles.",
                    3, 8.00m, 14, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Gon et ses compagnons découvrent les dangers de la tour céleste.",
                    4, 8.00m, 17, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Gon commence à développer ses capacités de combattant.",
                    5, 8.00m, 20, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Les affrontements de la tour céleste mettent les capacités de Gon à l'épreuve.",
                    6, 8.00m, 23, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Gon et Killua découvrent les règles du Nen et commencent leur véritable entraînement.",
                    7, 8.00m, 26, selectedAuthors, selectedGenres, selectedSeries)
            });

            // SLAM DUNK

            selectedAuthors = authors
                .Where(a => a.Name == "Takehiko Inoue")
                .ToList();

            selectedGenres = genres
                .Where(g => g.Name == "Sport"
                         || g.Name == "Drame"
                         || g.Name == "Comédie")
                .ToList();

            selectedSeries = series
                .First(s => s.Name == "Slam Dunk");

            mangas.AddRange(new[]
            {
                CreateManga("", default,
                    "Hanamichi Sakuragi rencontre Haruko et découvre le basketball.",
                    1, 7.90m, 8, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Hanamichi rejoint l'équipe du lycée Shohoku et découvre les difficultés de ce sport.",
                    2, 7.90m, 11, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "L'équipe de Shohoku commence à se préparer pour ses premières rencontres.",
                    3, 7.90m, 14, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Hanamichi poursuit son apprentissage et découvre l'esprit d'équipe.",
                    4, 7.90m, 17, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Shohoku doit affronter de nouveaux adversaires lors de rencontres décisives.",
                    5, 7.90m, 20, selectedAuthors, selectedGenres, selectedSeries)
            });

            // MONSTER

            selectedAuthors = authors
                .Where(a => a.Name == "Naoki Urasawa")
                .ToList();

            selectedGenres = genres
                .Where(g => g.Name == "Seinen"
                         || g.Name == "Mystère"
                         || g.Name == "Thriller")
                .ToList();

            selectedSeries = series
                .First(s => s.Name == "Monster");

            mangas.AddRange(new[]
            {
                CreateManga("", default,
                    "Le docteur Tenma sauve la vie d'un jeune garçon qui deviendra au centre d'une terrible affaire.",
                    1, 9.50m, 8, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Tenma découvre les conséquences de son choix et commence à rechercher Johan.",
                    2, 9.50m, 11, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "L'enquête autour de Johan révèle de nouveaux éléments inquiétants.",
                    3, 9.50m, 14, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Tenma poursuit sa quête tandis que les mystères entourant Johan s'approfondissent.",
                    4, 9.50m, 17, selectedAuthors, selectedGenres, selectedSeries)
            });

            // INUYASHA

            selectedAuthors = authors
                .Where(a => a.Name == "Rumiko Takahashi")
                .ToList();

            selectedGenres = genres
                .Where(g => g.Name == "Shonen"
                         || g.Name == "Aventure"
                         || g.Name == "Romance")
                .ToList();

            selectedSeries = series
                .First(s => s.Name == "Inuyasha");

            mangas.AddRange(new[]
            {
                CreateManga("", default,
                    "Kagome découvre le Japon féodal et rencontre le demi-démon Inuyasha.",
                    1, 8.00m, 8, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Kagome et Inuyasha commencent leur recherche des fragments de la perle de Shikon.",
                    2, 8.00m, 11, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Le duo rencontre de nouveaux ennemis attirés par les fragments de la perle.",
                    3, 8.00m, 14, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Inuyasha doit affronter les conséquences de son passé et protéger Kagome.",
                    4, 8.00m, 17, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "La quête des fragments entraîne les héros dans de nouveaux affrontements.",
                    5, 8.00m, 20, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Inuyasha et Kagome poursuivent leur aventure face à des adversaires toujours plus puissants.",
                    6, 8.00m, 23, selectedAuthors, selectedGenres, selectedSeries)
            });

            // FULLMETAL ALCHEMIST

            selectedAuthors = authors
                .Where(a => a.Name == "Hiromu Arakawa")
                .ToList();

            selectedGenres = genres
                .Where(g => g.Name == "Shonen"
                         || g.Name == "Action"
                         || g.Name == "Fantaisie")
                .ToList();

            selectedSeries = series
                .First(s => s.Name == "Fullmetal Alchemist");

            mangas.AddRange(new[]
            {
                CreateManga("", default,
                    "Edward et Alphonse Elric partent à la recherche de la pierre philosophale.",
                    1, 8.50m, 8, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Les frères Elric découvrent de nouveaux secrets liés à la transmutation humaine.",
                    2, 8.50m, 11, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Edward poursuit son enquête sur la pierre philosophale et les secrets de l'armée.",
                    3, 8.50m, 14, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Les frères rencontrent de nouveaux alliés et découvrent des expériences inquiétantes.",
                    4, 8.50m, 17, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "L'enquête des frères les rapproche des secrets les plus sombres du gouvernement.",
                    5, 8.50m, 20, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Edward et Alphonse affrontent les conséquences de leurs découvertes.",
                    6, 8.50m, 23, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Les homonculus dévoilent progressivement leurs intentions.",
                    7, 8.50m, 26, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Les frères Elric poursuivent leur quête malgré les dangers qui les entourent.",
                    8, 8.50m, 29, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Les révélations sur la pierre philosophale changent la compréhension des événements.",
                    9, 8.50m, 32, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Les affrontements s'intensifient et les frères doivent faire face à de nouveaux sacrifices.",
                    10, 8.50m, 35, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Edward et Alphonse se rapprochent de la vérité sur la conspiration qui menace leur pays.",
                    11, 8.50m, 38, selectedAuthors, selectedGenres, selectedSeries)
            });


            // JUJUTSU KAISEN

            selectedAuthors = authors
                .Where(a => a.Name == "Gege Akutami")
                .ToList();

            selectedGenres = genres
                .Where(g => g.Name == "Shonen"
                         || g.Name == "Action"
                         || g.Name == "Surnaturel")
                .ToList();

            selectedSeries = series
                .First(s => s.Name == "Jujutsu Kaisen");

            mangas.AddRange(new[]
            {
                CreateManga("", default,
                    "Yuji Itadori avale un objet maudit et se retrouve impliqué dans le monde des exorcistes.",
                    1, 8.00m, 8, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Yuji commence sa formation à l'école d'exorcisme et découvre ses nouveaux camarades.",
                    2, 8.00m, 11, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Les élèves affrontent de nouvelles malédictions lors d'une mission dangereuse.",
                    3, 8.00m, 14, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "L'événement entre les écoles de Tokyo et Kyoto met les exorcistes à l'épreuve.",
                    4, 8.00m, 17, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Les affrontements se multiplient tandis que les malédictions deviennent plus menaçantes.",
                    5, 8.00m, 20, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Yuji et ses compagnons font face à des adversaires particulièrement dangereux.",
                    6, 8.00m, 23, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Les événements prennent une tournure inquiétante et bouleversent le monde des exorcistes.",
                    7, 8.00m, 26, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Les exorcistes doivent faire face aux conséquences des événements précédents.",
                    8, 8.00m, 29, selectedAuthors, selectedGenres, selectedSeries)
            });

            // DEMON SLAYER

            selectedAuthors = authors
                .Where(a => a.Name == "Koyoharu Gotouge")
                .ToList();

            selectedGenres = genres
                .Where(g => g.Name == "Shonen"
                         || g.Name == "Action"
                         || g.Name == "Fantaisie")
                .ToList();

            selectedSeries = series
                .First(s => s.Name == "Demon Slayer");

            mangas.AddRange(new[]
            {
                CreateManga("", default,
                    "Tanjiro découvre que sa famille a été massacrée et que sa sœur Nezuko est devenue un démon.",
                    1, 7.90m, 8, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Tanjiro commence son entraînement pour devenir pourfendeur de démons.",
                    2, 7.90m, 11, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Tanjiro rencontre de nouveaux pourfendeurs et poursuit sa première mission.",
                    3, 7.90m, 14, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Tanjiro et ses compagnons affrontent de puissants démons dans une nouvelle mission.",
                    4, 7.90m, 17, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Les pourfendeurs se retrouvent confrontés à une menace particulièrement dangereuse.",
                    5, 7.90m, 20, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Tanjiro poursuit son combat pour protéger les humains et sauver sa sœur.",
                    6, 7.90m, 23, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Les combats contre les démons deviennent de plus en plus difficiles.",
                    7, 7.90m, 26, selectedAuthors, selectedGenres, selectedSeries)
            });

            // MY HERO ACADEMIA

            selectedAuthors = authors
                .Where(a => a.Name == "Kohei Horikoshi")
                .ToList();

            selectedGenres = genres
                .Where(g => g.Name == "Shonen"
                         || g.Name == "Action"
                         || g.Name == "Science-fiction")
                .ToList();

            selectedSeries = series
                .First(s => s.Name == "My Hero Academia");

            mangas.AddRange(new[]
            {
                CreateManga("", default,
                    "Izuku Midoriya rencontre All Might et découvre qu'il peut devenir un héros malgré son absence d'alter.",
                    1, 8.00m, 8, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Izuku commence ses études à Yuei et découvre les exigences de la formation héroïque.",
                    2, 8.00m, 11, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Les élèves participent à un exercice de combat opposant héros et vilains.",
                    3, 8.00m, 14, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "La classe 1-A participe à son premier événement sportif important.",
                    4, 8.00m, 17, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Le festival sportif se poursuit et les élèves doivent démontrer leurs capacités.",
                    5, 8.00m, 20, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Izuku affronte de nouveaux défis et commence à mieux comprendre son alter.",
                    6, 8.00m, 23, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Les élèves découvrent les réalités du travail des héros professionnels.",
                    7, 8.00m, 26, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Les apprentis héros doivent faire face à une nouvelle menace.",
                    8, 8.00m, 29, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Les rivalités et les dangers s'intensifient autour des élèves de Yuei.",
                    9, 8.00m, 32, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Izuku et ses camarades poursuivent leur progression vers le métier de héros.",
                    10, 8.00m, 35, selectedAuthors, selectedGenres, selectedSeries)
            });

            // FAIRY TAIL

            selectedAuthors = authors
                .Where(a => a.Name == "Hiro Mashima")
                .ToList();

            selectedGenres = genres
                .Where(g => g.Name == "Shonen"
                         || g.Name == "Aventure"
                         || g.Name == "Fantaisie")
                .ToList();

            selectedSeries = series
                .First(s => s.Name == "Fairy Tail");

            mangas.AddRange(new[]
            {
                CreateManga("", default,
                    "Lucy Heartfilia rencontre Natsu et rejoint la célèbre guilde Fairy Tail.",
                    1, 7.90m, 8, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Natsu, Lucy et Happy accomplissent leurs premières missions ensemble.",
                    2, 7.90m, 11, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "La guilde doit faire face à de nouveaux adversaires et protéger ses membres.",
                    3, 7.90m, 14, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Natsu et ses compagnons affrontent une guilde clandestine.",
                    4, 7.90m, 17, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Les aventures de Fairy Tail prennent une nouvelle dimension avec de puissants ennemis.",
                    5, 7.90m, 20, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "La guilde poursuit ses missions malgré les dangers qui menacent le monde magique.",
                    6, 7.90m, 23, selectedAuthors, selectedGenres, selectedSeries)
            });

            // BERSERK

            selectedAuthors = authors
                .Where(a => a.Name == "Kentaro Miura")
                .ToList();

            selectedGenres = genres
                .Where(g => g.Name == "Seinen"
                         || g.Name == "Action"
                         || g.Name == "Horreur")
                .ToList();

            selectedSeries = series
                .First(s => s.Name == "Berserk");

            mangas.AddRange(new[]
            {
                CreateManga("", default,
                    "Guts, un guerrier solitaire, parcourt un monde brutal et affronte de terribles créatures.",
                    1, 10.00m, 8, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Le passé de Guts commence à être dévoilé à travers sa rencontre avec la Troupe du Faucon.",
                    2, 10.00m, 11, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Guts découvre les liens qui unissent Griffith et les membres de sa troupe.",
                    3, 10.00m, 14, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "La Troupe du Faucon poursuit son ascension dans un royaume déchiré par la guerre.",
                    4, 10.00m, 17, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Les ambitions de Griffith et les relations entre les personnages prennent une nouvelle dimension.",
                    5, 10.00m, 20, selectedAuthors, selectedGenres, selectedSeries)
            });

            // UZUMAKI

            selectedAuthors = authors
                .Where(a => a.Name == "Junji Ito")
                .ToList();

            selectedGenres = genres
                .Where(g => g.Name == "Seinen"
                         || g.Name == "Horreur"
                         || g.Name == "Psychologique")
                .ToList();

            selectedSeries = series
                .First(s => s.Name == "Uzumaki");

            mangas.AddRange(new[]
            {
                CreateManga("", default,
                    "Kirie découvre que sa ville est progressivement envahie par d'étranges phénomènes liés aux spirales.",
                    1, 9.50m, 8, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Les habitants de Kurouzu continuent de subir les effets inquiétants de la malédiction des spirales.",
                    2, 9.50m, 11, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "La malédiction atteint son apogée et transforme profondément la ville et ses habitants.",
                    3, 9.50m, 14, selectedAuthors, selectedGenres, selectedSeries)
            });

            // DEATH NOTE

            selectedAuthors = authors
                .Where(a => a.Name == "Tsugumi Ohba"
                         || a.Name == "Takeshi Obata")
                .ToList();

            selectedGenres = genres
                .Where(g => g.Name == "Shonen"
                         || g.Name == "Mystère"
                         || g.Name == "Psychologique")
                .ToList();

            selectedSeries = series
                .First(s => s.Name == "Death Note");

            mangas.AddRange(new[]
            {
                CreateManga("", default,
                    "Light Yagami découvre le Death Note et commence à éliminer les criminels.",
                    1, 8.50m, 8, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "L'enquête de L progresse et Light doit protéger son identité secrète.",
                    2, 8.50m, 11, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Le duel intellectuel entre Light et L devient de plus en plus intense.",
                    3, 8.50m, 14, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "De nouveaux éléments viennent compliquer l'enquête autour de Kira.",
                    4, 8.50m, 17, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Light doit faire face à de nouveaux adversaires et protéger ses plans.",
                    5, 8.50m, 20, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "La confrontation entre les différents enquêteurs atteint un tournant important.",
                    6, 8.50m, 23, selectedAuthors, selectedGenres, selectedSeries)
            });

            // BAKUMAN

            selectedAuthors = authors
                .Where(a => a.Name == "Tsugumi Ohba"
                         || a.Name == "Takeshi Obata")
                .ToList();

            selectedGenres = genres
                .Where(g => g.Name == "Shonen"
                         || g.Name == "Drame"
                         || g.Name == "Romance")
                .ToList();

            selectedSeries = series
                .First(s => s.Name == "Bakuman");

            mangas.AddRange(new[]
            {
                CreateManga("", default,
                    "Moritaka et Akito décident de devenir mangakas et commencent à travailler sur leur premier manga.",
                    1, 8.00m, 8, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Les deux amis progressent dans leur projet et découvrent les difficultés du métier.",
                    2, 8.00m, 11, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Le duo cherche à améliorer son manga pour réussir à le faire publier.",
                    3, 8.00m, 14, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Les jeunes auteurs doivent faire face à la concurrence et aux exigences des éditeurs.",
                    4, 8.00m, 17, selectedAuthors, selectedGenres, selectedSeries)
            });

            // TOKYO GHOUL

            selectedAuthors = authors
                .Where(a => a.Name == "Sui Ishida")
                .ToList();

            selectedGenres = genres
                .Where(g => g.Name == "Seinen"
                         || g.Name == "Horreur"
                         || g.Name == "Drame")
                .ToList();

            selectedSeries = series
                .First(s => s.Name == "Tokyo Ghoul");

            mangas.AddRange(new[]
            {
                CreateManga("", default,
                    "Ken Kaneki devient un hybride après une rencontre tragique avec une goule.",
                    1, 9.00m, 8, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Kaneki apprend à vivre parmi les goules et découvre les règles de leur société.",
                    2, 9.00m, 11, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Les tensions entre humains et goules s'intensifient autour de Kaneki.",
                    3, 9.00m, 14, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Kaneki découvre de nouvelles facettes de sa transformation et de ses capacités.",
                    4, 9.00m, 17, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Les affrontements entre les enquêteurs et les goules deviennent plus violents.",
                    5, 9.00m, 20, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Kaneki doit faire face à des choix difficiles concernant son identité.",
                    6, 9.00m, 23, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Les événements bouleversent l'équilibre entre les différentes factions.",
                    7, 9.00m, 26, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Le destin de Kaneki prend une nouvelle direction après de terribles affrontements.",
                    8, 9.00m, 29, selectedAuthors, selectedGenres, selectedSeries)
            });

            // EYESHIELD 21

            selectedAuthors = authors
                .Where(a => a.Name == "Riichiro Inagaki"
                         || a.Name == "Yusuke Murata")
                .ToList();

            selectedGenres = genres
                .Where(g => g.Name == "Shonen"
                         || g.Name == "Sport"
                         || g.Name == "Comédie")
                .ToList();

            selectedSeries = series
                .First(s => s.Name == "Eyeshield 21");

            mangas.AddRange(new[]
            {
                CreateManga("", default,
                    "Sena Kobayakawa rejoint l'équipe de football américain du lycée Deimon sous le pseudonyme Eyeshield 21.",
                    1, 8.00m, 8, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Sena découvre les exigences du football américain et commence à développer ses compétences.",
                    2, 8.00m, 11, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Les Devil Bats poursuivent leur progression et affrontent de nouvelles équipes.",
                    3, 8.00m, 14, selectedAuthors, selectedGenres, selectedSeries)
            });

            // ONE PUNCH MAN

            selectedAuthors = authors
                .Where(a => a.Name == "ONE"
                         || a.Name == "Yusuke Murata")
                .ToList();

            selectedGenres = genres
                .Where(g => g.Name == "Seinen"
                         || g.Name == "Action"
                         || g.Name == "Comédie")
                .ToList();

            selectedSeries = series
                .First(s => s.Name == "One Punch Man");

            mangas.AddRange(new[]
            {
                CreateManga("", default,
                    "Saitama rencontre Genos et découvre les conséquences de sa puissance exceptionnelle.",
                    1, 8.50m, 8, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Saitama poursuit sa vie de héros tandis que de nouvelles menaces apparaissent.",
                    2, 8.50m, 11, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Les héros doivent faire face à des monstres toujours plus puissants.",
                    3, 8.50m, 14, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "L'association des héros se retrouve confrontée à de nouvelles menaces.",
                    4, 8.50m, 17, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Saitama poursuit ses aventures pendant que les autres héros affrontent de redoutables ennemis.",
                    5, 8.50m, 20, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Les affrontements entre héros et monstres prennent une ampleur considérable.",
                    6, 8.50m, 23, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "De nouvelles révélations viennent bouleverser l'association des héros.",
                    7, 8.50m, 26, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Saitama et ses compagnons doivent affronter des adversaires particulièrement dangereux.",
                    8, 8.50m, 29, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "La bataille contre l'association des monstres continue de s'intensifier.",
                    9, 8.50m, 32, selectedAuthors, selectedGenres, selectedSeries)
            });

            // CARDCAPTOR SAKURA

            selectedAuthors = authors
                .Where(a => a.Name == "CLAMP")
                .ToList();

            selectedGenres = genres
                .Where(g => g.Name == "Shojo"
                         || g.Name == "Fantaisie"
                         || g.Name == "Aventure")
                .ToList();

            selectedSeries = series
                .First(s => s.Name == "Cardcaptor Sakura");

            mangas.AddRange(new[]
            {
                CreateManga("", default,
                    "Sakura Kinomoto libère accidentellement les cartes de Clow et devient leur chasseuse.",
                    1, 7.90m, 8, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Sakura poursuit sa recherche des cartes magiques et apprend à maîtriser leurs pouvoirs.",
                    2, 7.90m, 11, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "De nouvelles cartes apparaissent et Sakura doit relever des défis toujours plus complexes.",
                    3, 7.90m, 14, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Sakura poursuit son apprentissage et découvre de nouveaux mystères autour des cartes.",
                    4, 7.90m, 17, selectedAuthors, selectedGenres, selectedSeries)
            });

            // VINLAND SAGA

            selectedAuthors = authors
                .Where(a => a.Name == "Makoto Yukimura")
                .ToList();

            selectedGenres = genres
                .Where(g => g.Name == "Seinen"
                         || g.Name == "Historique"
                         || g.Name == "Action")
                .ToList();

            selectedSeries = series
                .First(s => s.Name == "Vinland Saga");

            mangas.AddRange(new[]
            {
                CreateManga("", default,
                    "Thorfinn grandit auprès de son père Thors et découvre la brutalité du monde viking.",
                    1, 9.00m, 8, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Après un événement tragique, Thorfinn rejoint le groupe d'Askeladd pour se venger.",
                    2, 9.00m, 11, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Thorfinn poursuit son existence de guerrier au milieu des conflits vikings.",
                    3, 9.00m, 14, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Les ambitions politiques et les conflits prennent une place importante dans l'histoire.",
                    4, 9.00m, 17, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Thorfinn doit faire face aux conséquences de ses choix et de son passé.",
                    5, 9.00m, 20, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Les événements poussent Thorfinn à remettre en question sa vision de la violence.",
                    6, 9.00m, 23, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Une nouvelle étape de la vie de Thorfinn commence loin des champs de bataille.",
                    7, 9.00m, 26, selectedAuthors, selectedGenres, selectedSeries)
            });

            // ASTRO BOY

            selectedAuthors = authors
                .Where(a => a.Name == "Osamu Tezuka")
                .ToList();

            selectedGenres = genres
                .Where(g => g.Name == "Shonen"
                         || g.Name == "Science-fiction"
                         || g.Name == "Aventure")
                .ToList();

            selectedSeries = series
                .First(s => s.Name == "Astro Boy");

            mangas.AddRange(new[]
            {
                CreateManga("", default,
                    "Astro, un robot doté de sentiments humains, découvre le monde qui l'entoure.",
                    1, 7.50m, 8, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Astro poursuit ses aventures et protège les humains contre différentes menaces.",
                    2, 7.50m, 11, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Le jeune robot affronte de nouveaux adversaires et découvre les limites de ses pouvoirs.",
                    3, 7.50m, 14, selectedAuthors, selectedGenres, selectedSeries)
            });

            // DETECTIVE CONAN

            selectedAuthors = authors
                .Where(a => a.Name == "Gosho Aoyama")
                .ToList();

            selectedGenres = genres
                .Where(g => g.Name == "Shonen"
                         || g.Name == "Mystère"
                         || g.Name == "Thriller")
                .ToList();

            selectedSeries = series
                .First(s => s.Name == "Detective Conan");

            mangas.AddRange(new[]
            {
                CreateManga("", default,
                    "Shinichi Kudo est transformé en enfant après avoir été victime d'une mystérieuse organisation.",
                    1, 7.90m, 8, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Conan commence à résoudre des enquêtes tout en cachant sa véritable identité.",
                    2, 7.90m, 11, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Le jeune détective découvre de nouvelles affaires criminelles complexes.",
                    3, 7.90m, 14, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Conan poursuit ses investigations et se rapproche progressivement de l'organisation.",
                    4, 7.90m, 17, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "De nouvelles enquêtes mettent les capacités de déduction de Conan à l'épreuve.",
                    5, 7.90m, 20, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Conan doit résoudre de nouvelles affaires tout en protégeant son secret.",
                    6, 7.90m, 23, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Les enquêtes deviennent plus complexes et les indices sur l'organisation s'accumulent.",
                    7, 7.90m, 26, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Conan se retrouve confronté à de nouveaux mystères et à des suspects inattendus.",
                    8, 7.90m, 29, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Une nouvelle série d'enquêtes pousse Conan à utiliser toute son intelligence.",
                    9, 7.90m, 32, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Conan poursuit sa lutte pour découvrir la vérité derrière l'organisation mystérieuse.",
                    10, 7.90m, 35, selectedAuthors, selectedGenres, selectedSeries)
            });

            // JOJO'S BIZARRE ADVENTURE

            selectedAuthors = authors
                .Where(a => a.Name == "Hirohiko Araki")
                .ToList();

            selectedGenres = genres
                .Where(g => g.Name == "Shonen"
                         || g.Name == "Action"
                         || g.Name == "Surnaturel")
                .ToList();

            selectedSeries = series
                .First(s => s.Name == "JoJo's Bizarre Adventure");

            mangas.AddRange(new[]
            {
                CreateManga("", default,
                    "Jonathan Joestar découvre les véritables intentions de Dio Brando.",
                    1, 8.90m, 8, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Jonathan poursuit son combat contre Dio et découvre les secrets du masque de pierre.",
                    2, 8.90m, 11, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Le destin de la famille Joestar se poursuit à travers une nouvelle génération.",
                    3, 8.90m, 14, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Joseph Joestar doit affronter de nouvelles menaces surnaturelles.",
                    4, 8.90m, 17, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Les aventures de Joseph prennent une tournure décisive face à ses adversaires.",
                    5, 8.90m, 20, selectedAuthors, selectedGenres, selectedSeries)
            });

            // BEASTARS

            selectedAuthors = authors
                .Where(a => a.Name == "Paru Itagaki")
                .ToList();

            selectedGenres = genres
                .Where(g => g.Name == "Seinen"
                         || g.Name == "Drame"
                         || g.Name == "Romance")
                .ToList();

            selectedSeries = series
                .First(s => s.Name == "Beastars");

            mangas.AddRange(new[]
            {
                CreateManga("", default,
                    "Legoshi, un loup gris réservé, est confronté aux tensions entre herbivores et carnivores.",
                    1, 8.50m, 8, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Legoshi tente de comprendre ses sentiments pour Haru tout en poursuivant son enquête.",
                    2, 8.50m, 11, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Les relations entre les élèves deviennent plus complexes après les événements précédents.",
                    3, 8.50m, 14, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Legoshi poursuit sa recherche de vérité dans un monde marqué par les préjugés.",
                    4, 8.50m, 17, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Les tensions entre les différentes espèces prennent une nouvelle ampleur.",
                    5, 8.50m, 20, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Legoshi doit faire face aux conséquences de ses choix et de ses sentiments.",
                    6, 8.50m, 23, selectedAuthors, selectedGenres, selectedSeries)
            });

            // THE CLIMBER

            selectedAuthors = authors
                .Where(a => a.Name == "Shinichi Sakamoto")
                .ToList();

            selectedGenres = genres
                .Where(g => g.Name == "Seinen"
                         || g.Name == "Sport"
                         || g.Name == "Psychologique")
                .ToList();

            selectedSeries = series
                .First(s => s.Name == "The Climber");

            mangas.AddRange(new[]
            {
                CreateManga("", default,
                    "Buntarô Mori découvre l'escalade et développe une fascination pour les sommets.",
                    1, 9.00m, 8, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Buntarô poursuit son apprentissage et cherche à repousser ses limites physiques.",
                    2, 9.00m, 11, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "L'alpinisme devient une véritable obsession pour Buntarô, qui cherche à conquérir de nouveaux sommets.",
                    3, 9.00m, 14, selectedAuthors, selectedGenres, selectedSeries)
            });

            // KAGUYA-SAMA: LOVE IS WAR

            selectedAuthors = authors
                .Where(a => a.Name == "Aka Akasaka")
                .ToList();

            selectedGenres = genres
                .Where(g => g.Name == "Seinen"
                         || g.Name == "Romance"
                         || g.Name == "Comédie")
                .ToList();

            selectedSeries = series
                .First(s => s.Name == "Kaguya-sama: Love is War");

            mangas.AddRange(new[]
            {
                CreateManga("", default,
                    "Kaguya Shinomiya et Miyuki Shirogane tentent de pousser l'autre à avouer ses sentiments.",
                    1, 8.00m, 8, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Les deux étudiants poursuivent leurs stratégies amoureuses au conseil des élèves.",
                    2, 8.00m, 11, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "De nouveaux jeux psychologiques et situations comiques compliquent leur relation.",
                    3, 8.00m, 14, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Kaguya et Shirogane continuent leur bataille sentimentale malgré leurs sentiments grandissants.",
                    4, 8.00m, 17, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Les membres du conseil des élèves vivent de nouvelles situations aussi drôles qu'embarrassantes.",
                    5, 8.00m, 20, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Les relations entre les personnages évoluent au fil de nouvelles stratégies amoureuses.",
                    6, 8.00m, 23, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Les sentiments de Kaguya et Shirogane deviennent de plus en plus difficiles à dissimuler.",
                    7, 8.00m, 26, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Le conseil des élèves traverse de nouvelles aventures mêlant humour et romance.",
                    8, 8.00m, 29, selectedAuthors, selectedGenres, selectedSeries)
            });

            // DORAEMON

            selectedAuthors = authors
                .Where(a => a.Name == "Fujiko F. Fujio")
                .ToList();

            selectedGenres = genres
                .Where(g => g.Name == "Kodomo"
                         || g.Name == "Comédie"
                         || g.Name == "Science-fiction")
                .ToList();

            selectedSeries = series
                .First(s => s.Name == "Doraemon");

            mangas.AddRange(new[]
            {
                CreateManga("", default,
                    "Doraemon, un chat robot venu du futur, arrive chez Nobita pour l'aider dans sa vie quotidienne.",
                    1, 7.50m, 8, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Nobita découvre de nouveaux gadgets du futur et provoque des situations inattendues.",
                    2, 7.50m, 11, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Doraemon utilise ses inventions pour aider Nobita à résoudre ses problèmes.",
                    3, 7.50m, 14, selectedAuthors, selectedGenres, selectedSeries),

                CreateManga("", default,
                    "Nobita et ses amis vivent de nouvelles aventures grâce aux gadgets extraordinaires de Doraemon.",
                    4, 7.50m, 17, selectedAuthors, selectedGenres, selectedSeries)
            });*/

            // INSERTION EN BASE DE DONNÉES

            _mangaRepository.Add(mangas);
        }

        // MÉTHODE DE CRÉATION D'UN MANGA

        private Manga CreateManga(
            string isbn,
            DateOnly releaseDate,
            string summary,
            int volume,
            decimal price,
            int quantity,
            List<Author> authors,
            List<Genre> genres,
            Series series)
        {
            return new Manga
            {
                ISBN = isbn,
                ReleaseDate = releaseDate,

                Volume = volume.ToString(),
                Summary = summary,

                PriceExVAT = price,
                PriceVAT = Math.Round(price * 1.21m, 2),
                Quantity = quantity,
                StockAlert = 5,
                DiscountValue = null,
                Active = true,
                ImagePath = "https://covers.openlibrary.org/b/isbn/"+isbn+"-L.jpg",

                Authors = authors,
                Genres = genres,
                Series = series
            };
        }
    }
}
