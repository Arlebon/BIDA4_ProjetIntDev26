
using System.Linq;
using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Http;
using PIDJunior.BLL.Exceptions.Manga;
using PIDJunior.DAL.Repositories;
using PIDJunior.DL.Entities;

namespace PIDJunior.BLL.Services
{
    public class MangaService
    {
        private readonly MangaRepository _mangaRepository;
        private readonly SeriesRepository _seriesRepository;
        private readonly GenreRepository _genreRepository;
        private readonly AuthorRepository _authorRepository;
        private readonly ImageService _imageService;

        public MangaService(MangaRepository mangaRepository, SeriesRepository seriesRepository, GenreRepository genreRepository, AuthorRepository authorRepository , ImageService imageService)
        {
            _mangaRepository = mangaRepository;
            _authorRepository = authorRepository;
            _seriesRepository = seriesRepository;
            _genreRepository = genreRepository;
            _imageService = imageService;
        }

        public void Add(Manga m, IFormFile? image)
        {
            Series series = _seriesRepository.Resolve(m.Series);

            List<Author> authors = m.Authors
                .Select(a => _authorRepository.Resolve(a))
                .ToList();

            List<Genre> genres = m.Genres
                .Select(a=> _genreRepository.Resolve(a))
                .ToList();

            if (!Regex.IsMatch(m.ISBN, @"^\d{13}$"))
                throw new ArgumentException("ISBN invalide.");

            if (_mangaRepository.ExistByISBN(m))
                throw new MangaAlreadyExistsException();

            m.Series = series;
            m.Authors = authors;
            m.Genres = genres;
            if (image != null)
            {
                m.ImagePath = _imageService.Save(image, "manga", m.ISBN);
            }
            else
            {
             m.ImagePath = _imageService.CoverExistOpenLibrary(m.ISBN);  
            }

            _mangaRepository.Add(m);
        }

        public Manga GetOne(int id)
        {
            Manga? manga = _mangaRepository?.GetOne(id);
            if (manga == null)
                throw new MangaNotFoundException();
            return manga;
        }
        //Est utiliser par ProductService pour le cas ou on afficher goodies et manga
        public List<Manga> GetAllForAdmin(int page, int limit, string? name, string? isbn , bool active)
        {
            var (series, volume) = ExtractSeriesAndVolume(name);
            return _mangaRepository.GetAllForAdminProduct(page, limit, series, isbn, volume,active);
        }
        //Est utiliser dans tout les  cas pour filtrer sauf si c est product
        public List<Manga> GetAll(int page, int limit,string?name, string? author, string? isbn,string?genre, bool active)
        {
            var (series, volume) = ExtractSeriesAndVolume(name);
            return _mangaRepository.GetAll(page, limit, author, isbn,genre, series, volume, active);
        }   
        //Est utiliser dans tout les  cas pour count sur le filtre sauf si c est product
        public int GetCount(string?name, string?author, string?isbn, string?genre,bool active)
        {
            var (series, volume) = ExtractSeriesAndVolume(name);
            return _mangaRepository.GetCount( author , isbn , genre,series,volume , active);
        }
        public void ChangeActiveStatus(int id)
        {
            Manga? manga = _mangaRepository.GetOne(id);
            if (manga == null)
                throw new MangaNotFoundException();
            manga.Active = !manga.Active;
            _mangaRepository.Update(manga);
        }
        //Est utiliser par ProductService dans le cas de count pour goodies et manga
        public int GetCountAdmin(string? name, string? isbn , bool active)
        {
            var (series, volume) = ExtractSeriesAndVolume(name);
            return _mangaRepository.GetCountAdmin(series, isbn, volume, active);
        }
        //Retourne la liste des nouveaux manga.
        public List<Manga> GetMangaCarrousel()
        {
            return _mangaRepository.GetMangaCarrousel();
        }

        //Sert a extraire la series et le volume d'un string envoyer
        private (string? Series, string? Volume) ExtractSeriesAndVolume(string? name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return (null, null);

            string normalizedName = Regex.Replace(name.Trim(), @"\s+", " ");

            var splitName = normalizedName.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            string? volume = null;

            if (int.TryParse(splitName[^1], out _))
            {
                volume = splitName[^1];
                splitName = splitName[..^1];
            }
            string? series = splitName.Length > 0
                ? string.Join(" ", splitName)
                : null;

            return (series, volume);
        }
    }
}
