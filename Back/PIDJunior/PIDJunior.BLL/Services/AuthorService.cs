using System;
using System.Collections.Generic;
using System.Text;
using PIDJunior.BLL.Exceptions.Author;
using PIDJunior.DAL.Repositories;
using PIDJunior.DL.Entities;

namespace PIDJunior.BLL.Services
{
    public class AuthorService
    {
        private readonly AuthorRepository _authorRepository;

        public AuthorService(AuthorRepository authorRepository)
        {
            _authorRepository = authorRepository;
        }

        public void Add(Author author)
        {
            if (_authorRepository.ExistByName(author))
                throw new AuthorAlreadyExistException();
            _authorRepository.Add(author);
        }

        public List<Author> GetAll(string? filter)
        {
            return _authorRepository.GetAll(filter).ToList();
        }
    }
}
