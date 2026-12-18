using System;
using System.Collections.Generic;
using System.Text;
using PIDJunior.BLL.Enums;
using PIDJunior.DAL.Repositories;
using PIDJunior.DL.Entities;

namespace PIDJunior.BLL.Services
{
    public  class ProductService
    {
        private ProductRepository _productRepository;
        private readonly Dictionary<ProductType, Func<int, int, string?, string?, List<Product>>> _handlersGet;

        private readonly Dictionary<ProductType, Func<string?, string?, int>> _handlersCount;
        public ProductService(ProductRepository productRepository,MangaRepository mangaRepository , GoodieRepository goodieRepository ) 
        { 
            _productRepository = productRepository;
            _handlersGet = new()
            {
                {
                    ProductType.Goodie,(a, b, c, d) => goodieRepository.GetAll(a, b, c, d).Cast<Product>().ToList()
                },
                {
                    ProductType.Manga,(a, b, c, d) => mangaRepository.GetAllForAdmin(a, b, c, d).Cast<Product>().ToList()
                },
            };
            _handlersCount = new()
            {
                {
                    ProductType.Goodie,(a, b) => goodieRepository.GetCount(a, b)
                },
                {
                    ProductType.Manga,(a, b) => mangaRepository.GetCountAdmin(a, b)
                },
            };
        }    
        
        public List<Product> GetAllProductAdmin(int page, int limit, string? name, string? ean , ProductType? productEnum)
        {
            if (productEnum != null)
                return _handlersGet[productEnum.Value](page , limit , name , ean);
            return _productRepository.GetAllForAdmin(page, limit, name, ean);
        }

        public int GetCount(string? name, string? ean, ProductType? productEnum)
        {
            if (productEnum != null)
                return _handlersCount[productEnum.Value](name, ean);

            return _productRepository.GetCount(name, ean);
        }
    }
}
