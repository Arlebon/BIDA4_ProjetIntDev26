using Isopoh.Cryptography.Argon2;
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
            if(_userRepository.ExistByEmailOrUsername(user))
                throw new NotImplementedException();

            user.Password = Argon2.Hash(user.Password);

            _userRepository.Add(user);
        }

        public User Login(string login, string password)
        {
            User? user = _userRepository.GetOneByEmailOrUsername(login);

            if (user == null)
                throw new NotImplementedException();

            if (!Argon2.Verify(user.Password, password))
                throw new NotImplementedException();

            return user;
        }
    }
}
