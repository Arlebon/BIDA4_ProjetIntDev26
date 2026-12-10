using Isopoh.Cryptography.Argon2;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.IdentityModel.Tokens;
using PIDJunior.DAL.Repositories;
using PIDJunior.DL.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace PIDJunior.DAL.Database.Seeders
{
    public class UserSeeder
    {
        private readonly UserRepository _userRepository;

        public UserSeeder(UserRepository userRepository)
        {
            _userRepository = userRepository;
        }
        
        public void Seed()
        {
            if (!_userRepository.GetAll().Any())
            {
                List<User> users = new List<User>()
                {
                    CreateUser("Admin", "admin@admin.com", true, "Admin=1234"),
                    CreateUser("Nino", "nino@nino.com", false, "Nino=1234"),
                    CreateUser("Arnaud", "arnaud@arnaud.com", false, "Arnaud=1234"),
                };

                _userRepository.Add(users);
            }
        }

        private User CreateUser(string username, string email, bool isAdmin, string password)
        {
            return new User()
            {
                Username = username,
                Email = email,
                IsAdmin = isAdmin,
                Password = Argon2.Hash(password)
            };
        }
    }
}
