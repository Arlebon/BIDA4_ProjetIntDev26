using PIDJunior.DAL.Repositories;
using PIDJunior.DL.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace PIDJunior.BLL.Services
{
    public class ShoppingCartService
    {
        private readonly ShoppingCartRepository _shoppingCartRepository;

        public ShoppingCartService(ShoppingCartRepository shoppingCartRepository)
        {
            _shoppingCartRepository = shoppingCartRepository;
        }

        public ShoppingCart? GetOneByUserId(int userId)
        {
            return _shoppingCartRepository.GetOneByUserId(userId);
        }
    }
}
