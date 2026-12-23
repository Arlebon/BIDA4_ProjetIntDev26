using EntityToolbox;
using PIDJunior.DAL.Database;
using PIDJunior.DL.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace PIDJunior.DAL.Repositories
{
    public class UserRepository: BaseRepository<User>
    {
        public UserRepository(PIDJuniorContext context): base(context) { }

        public bool ExistByEmailOrUsername(User user)
        {
            return ExistByEmail(user.Email) || ExistByUsername(user.Username);
        }

        private bool ExistByEmail(string email)
        {
            return _set.Any(u => u.Email == email);
        }

        private bool ExistByUsername(string username)
        {
            return _set.Any(u => u.Username == username);
        }

        public User? GetOneByEmailOrUsername(string login)
        {
            return _set.FirstOrDefault(u => u.Username == login ||  u.Email == login);
        }

        public List<User> GetAll(int page, int limit)
        {
            return _set.OrderBy(u => u.Username)
                .Skip((page - 1) * limit)
                .Take(limit)
                .ToList();
        }
    }
}
