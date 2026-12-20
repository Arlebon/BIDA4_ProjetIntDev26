using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PIDJunior.BLL.Exceptions.Author;
using PIDJunior.BLL.Exceptions.Genre;
using PIDJunior.BLL.Exceptions.Manga;
using PIDJunior.BLL.Exceptions.Series;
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

        public MangaService(MangaRepository mangaRepository, SeriesRepository seriesRepository, GenreRepository genreRepository, AuthorRepository authorRepository)
        {
            _mangaRepository = mangaRepository;
            _authorRepository = authorRepository;
            _seriesRepository = seriesRepository;
            _genreRepository = genreRepository;
        }

        public void Add(Manga m, int seriesId, List<int> authorsId, List<int> genresId)
        {
            Series? series = _seriesRepository.GetOne(seriesId) ?? throw new SeriesNotFoundException();
            List<Author> authors = authorsId.Select(x => _authorRepository.GetOne(x)!).ToList();
            if (authors.Count == 0 || authors.Any(a => a == null))
                throw new AuthorNotFoundException();
            List<Genre> genres = genresId.Select(x => _genreRepository.GetOne(x)!).ToList();
            if (genres.Count == 0 || genres.Any(g => g == null))
                throw new GenreNotFoundException();
            if (_mangaRepository.ExistByISBN(m))
                throw new MangaAlreadyExistsException();
            m.Authors = authors;
            m.Series = series;
            m.Genres = genres;
            _mangaRepository.Add(m);
        }
        public Manga GetOne(int id)
        {
            Manga? manga = _mangaRepository?.GetOne(id);
            if (manga == null)
                throw new MangaNotFoundException();
            return manga;
        }
        public List<Manga> GetAllForAdmin(int page, int limit, string? name, string? isbn)
        {
            string? series = null;
            string? volume = null;
            if (!string.IsNullOrWhiteSpace(name))
            {
                name = Regex.Replace(name.Trim(), @"\s+", " ");
                var splitName = name.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (int.TryParse(splitName[^1], out _))
                {
                    volume = splitName[^1];
                    splitName = splitName[..^1];
                }
                series = splitName.Length > 0 ? string.Join(" ", splitName) : string.Empty;
            }
            return _mangaRepository.GetAllForAdmin(page, limit, series, isbn, volume);
        }
        public List<Manga> GetAll(int page, int limit, string? genre, string? author, string? series)
        {
            return _mangaRepository.GetAll(page, limit, author, genre, series);
        }

        public int GetCount()
        {
            return _mangaRepository.GetCount();
        }
        public void ChangeActiveStatus(int id)
        {
            Manga? manga = _mangaRepository.GetOne(id);
            if (manga == null)
                throw new MangaNotFoundException();
            manga.Active = !manga.Active;
            _mangaRepository.Update(manga);
        }

        public int GetCountAdmin(string? name, string? isbn)
        {
            string? series = null;
            string? volume = null;
            if (!string.IsNullOrWhiteSpace(name))
            {
                name = Regex.Replace(name.Trim(), @"\s+", " ");
                var splitName = name.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (int.TryParse(splitName[^1], out _))
                {
                    volume = splitName[^1];
                    splitName = splitName[..^1];
                }
                series = splitName.Length > 0 ? string.Join(" ", splitName) : string.Empty;
            }
            return _mangaRepository.GetCountAdmin(series, isbn, volume);
        }
    }
}
