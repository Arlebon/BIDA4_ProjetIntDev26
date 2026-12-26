using System;
using System.Collections.Generic;
using System.Text;
using PIDJunior.BLL.Exceptions.Genre;
using PIDJunior.DAL.Repositories;
using PIDJunior.DL.Entities;

namespace PIDJunior.BLL.Services
{
    public class GenreService
    {
        private readonly GenreRepository _genreRepository;

        public GenreService(GenreRepository genreRepository)
        {
            _genreRepository = genreRepository;
        }

        public void Add(Genre genre)
        {
            if (_genreRepository.ExistByName(genre))
                throw new GenreAlreadyExistException();
            _genreRepository.Add(genre);
        }

        public List<Genre> GetAll(string? filter)
        {
            return _genreRepository.GetAll(filter).ToList();
        }
    }
}
