using Isopoh.Cryptography.Argon2;
using PIDJunior.BLL.Exceptions.User;
using PIDJunior.DAL.Repositories;
using PIDJunior.DL.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace PIDJunior.BLL.Services
{
    public class UserService
    {
        private readonly UserRepository _userRepository;
        public UserService(UserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public void Register(User user)
        {
            if (_userRepository.ExistByEmailOrUsername(user))
                throw new UserAlreadyExistsException();

            user.Password = Argon2.Hash(user.Password);

            _userRepository.Add(user);
        }

        public User Login(string login, string password)
        {
            User? user = _userRepository.GetOneByEmailOrUsername(login);

            if (user == null)
                throw new UserBadRequestException("Login failed");

            if (!Argon2.Verify(user.Password, password))
                throw new UserBadRequestException("Login failed");

            return user;
        }

        public List<User> GetAll(int page, int limit)
        {
            return _userRepository.GetAll(page, limit);
        }

        public int GetCount()
        {
            return _userRepository.GetCount();
        }

        public void Promote(int id)
        {
            User? user = _userRepository.GetOne(id);

            if (user == null)
                throw new UserNotFoundException();

            if (user.IsAdmin)
                throw new UserAlreadyAdminException();

            user.IsAdmin = true;

            _userRepository.Update(user);
        }
    }
}
