using Microsoft.AspNetCore.Builder;
using PIDJunior.BLL.Exceptions.Cart;
using PIDJunior.BLL.Exceptions.Product;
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
        private readonly ProductRepository _productRepository;
        private readonly UserRepository _userRepository;

        public ShoppingCartService(ShoppingCartRepository shoppingCartRepository, ProductRepository productRepository, UserRepository userRepository)
        {
            _shoppingCartRepository = shoppingCartRepository;
            _productRepository = productRepository;
            _userRepository = userRepository;
        }

        public ShoppingCart? GetOneByUserId(int userId)
        {
            return _shoppingCartRepository.GetOneByUserId(userId);
        }

        public void AddOrUpdateProduct(int userId, ShoppingCartProduct shoppingCartProduct)
        {
            ShoppingCart? cart = _shoppingCartRepository.GetOneByUserId(userId);
            Product? product = _productRepository.GetOne(shoppingCartProduct.ProductId);

            if (product == null)
                throw new ProductNotFoundException();

            if (shoppingCartProduct.Quantity > product.Quantity)
                throw new ProductNotEnoughStockException();

            shoppingCartProduct.Product = product;

            if (cart == null)
            {
                cart = new ShoppingCart()
                {
                    User = _userRepository.GetOne(userId)!,
                    Products = new List<ShoppingCartProduct>
                    {
                        shoppingCartProduct,
                    },
                    LastModifiedDate = DateTime.UtcNow
                };
                _shoppingCartRepository.Add(cart);
            }
            else
            {
                ShoppingCartProduct? sameProduct = cart.Products.FirstOrDefault(p => p.ProductId == shoppingCartProduct.ProductId);

                if (sameProduct != null)
                {
                    if (sameProduct.Quantity + shoppingCartProduct.Quantity > product.Quantity)
                        throw new ProductNotEnoughStockException();

                    sameProduct.Quantity += shoppingCartProduct.Quantity;

                    if (sameProduct.Quantity <= 0)
                        cart.Products.Remove(sameProduct);
                }
                else
                    cart.Products.Add(shoppingCartProduct);

                if (cart.Products.Count == 0)
                    _shoppingCartRepository.Delete(cart);
                else
                {
                    cart.LastModifiedDate = DateTime.UtcNow;
                    _shoppingCartRepository.Update(cart);
                }
            }
        }

        public void RemoveProduct(int userId, int productId)
        {
            ShoppingCart? cart = _shoppingCartRepository.GetOneByUserId(userId);

            if (cart == null)
                throw new CartNotFoundException();

            ShoppingCartProduct? product = cart.Products.FirstOrDefault(p => p.ProductId == productId);

            if (product == null)
                throw new ProductNotFoundException();

            cart.Products.Remove(product);

            if (cart.Products.Count == 0)
                _shoppingCartRepository.Delete(cart);
            else
            {
                cart.LastModifiedDate = DateTime.UtcNow;
                _shoppingCartRepository.Update(cart);
            }
        }

        public void DeleteCart(int userId)
        {
            ShoppingCart? cart = _shoppingCartRepository.GetOneByUserId(userId);

            if (cart == null)
                throw new CartNotFoundException();

            _shoppingCartRepository.Delete(cart);
        }
    }
}
