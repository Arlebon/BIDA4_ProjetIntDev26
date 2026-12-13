using System;
using System.Collections.Generic;
using System.Text;
using PIDJunior.BLL.Exceptions.Address;
using PIDJunior.BLL.Exceptions.Cart;
using PIDJunior.BLL.Exceptions.Order;
using PIDJunior.BLL.Exceptions.Product;
using PIDJunior.BLL.Exceptions.User;
using PIDJunior.DAL.Repositories;
using PIDJunior.DL.Entities;

namespace PIDJunior.BLL.Services
{
    public class OrderService
    {
        private readonly ShoppingCartRepository _shoppingCartRepository;
        private readonly UserRepository _userRepository;
        private readonly OrderRepository _orderRepository;
        private readonly AddressRepository _addressRepository;

        public OrderService(ShoppingCartRepository shoppingCartRepository, UserRepository userRepository, OrderRepository orderRepository , AddressRepository addressRepository)
        {
            _shoppingCartRepository = shoppingCartRepository;
            _userRepository = userRepository;
            _orderRepository = orderRepository;
            _addressRepository = addressRepository;
        }

        public void AddOrder(int userid, Order order)
        {
            ShoppingCart? shoppingCart = _shoppingCartRepository.GetOneByUserId(userid);
            Address? address;
            if (shoppingCart == null)
                throw new CartNotFoundException();
            if (order.TotalPrice != shoppingCart.Products.Select(s_p => s_p.Product.PriceVAT).Sum())
                throw new ProductPriceChangeException();
            if (shoppingCart.Products.Any(s_p => s_p.Product.Quantity < s_p.Quantity))
                throw new ProductNotEnoughStockException();
            address = _addressRepository.AddOrGetAddress(order.Address);
            if (address == null)
                throw new PickUpPointAddressNotFoundException();
            order.Address = address;
            order.User = _userRepository.GetOne(userid)!;
            if (order.User == null)
                throw new UserBadRequestException(); 
            order.OrderStatus = "Pending";
            order.OrderProducts = shoppingCart.Products.Select(s_p => new OrderProduct
            {
                Quantity = s_p.Quantity,
                PriceVATAtOrder = s_p.Product.PriceVAT,
                Product = s_p.Product,
                ProductId = s_p.ProductId
            }).ToList();
            foreach (var orderProduct in order.OrderProducts)
            {
                orderProduct.Product.Quantity -= orderProduct.Quantity;
            }

            _orderRepository.Add(order);

            /* if(STRIPE-error)
            {
                foreach (var orderProduct in order.OrderProducts)
                {
                    orderProduct.Product.Quantity += orderProduct.Quantity;
                }
                orderRepository.Delete(order);
                throw new NotImplementedException(); //StripeErrorException
            }
             */
            order.OrderStatus = "Delivery";
            order.OrderDate = DateTime.UtcNow;
            _orderRepository.Update(order);
            _shoppingCartRepository.Delete(shoppingCart);

        }

        public List<Order> GetAllOrder(int userId)
        {
            return _orderRepository.GetAllOrderFromUserId(userId);
        }

        public Order GetOrderDetailsById(int orderid)
        {
           Order? order = _orderRepository.GetOrderById(orderid);
            if (order == null)
                throw new OrderNotFoundException();
            return order;
        }
    }
}
