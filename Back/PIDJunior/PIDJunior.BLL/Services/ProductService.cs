using PIDJunior.BLL.Enums;
using PIDJunior.BLL.Exceptions.Goodie;
using PIDJunior.BLL.Exceptions.Product;
using PIDJunior.DAL.Repositories;
using PIDJunior.DL.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace PIDJunior.BLL.Services
{
    public  class ProductService
    {
        private ProductRepository _productRepository;
        private GoodieService _goodieService;
        private MangaService _mangaService;
        private readonly Dictionary<ProductType, Func<int, int, string?, string?, bool, List<Product>>> _handlersGet;

        private readonly Dictionary<ProductType, Func<string?, string?,bool, int>> _handlersCount;
        public ProductService(ProductRepository productRepository,MangaService mangaService , GoodieService goodieService ) 
        { 
            _productRepository = productRepository;
            _mangaService = mangaService;
            _goodieService = goodieService;
            _handlersGet = new()
            {
                {
                    ProductType.Goodie,(a, b, c, d, e) => _goodieService.GetAll(a, b, c, d , e).Cast<Product>().ToList()
                },
                {
                    ProductType.Manga,(a, b, c, d, e) => _mangaService.GetAllForAdmin(a, b, c, d, e).Cast<Product>().ToList()
                },
            };
            _handlersCount = new()
            {
                {
                    ProductType.Goodie,(a, b, c) => _goodieService.GetCount(a, b, c)
                },
                {
                    ProductType.Manga,(a, b, c) => _mangaService.GetCountAdmin(a, b ,c)
                },
            };
        }    
        
        public List<Product> GetAllProductAdmin(int page, int limit, string? name, string? ean , ProductType? productEnum, bool active)
        {
            if (productEnum != null)
                return _handlersGet[productEnum.Value](page , limit , name , ean, active);
            if(name!=null)
            name = Regex.Replace(name.Trim(), @"\s+", " ");
            string? volume = null;
            if (!string.IsNullOrWhiteSpace(name))
            {
                var splitName = name.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (int.TryParse(splitName[^1], out _))
                {
                    volume = splitName[^1];
                }
            }
            return _productRepository.GetAllForAdmin(page, limit, name, ean , volume, active);
        }

        public int GetCount(string? name, string? ean, ProductType? productEnum, bool active)
        {
            if (productEnum != null)
                return _handlersCount[productEnum.Value](name, ean, active);
            if(name != null)
            name = Regex.Replace(name.Trim(), @"\s+", " ");
            return _mangaService.GetCountAdmin(name, ean, active) + _goodieService.GetCount(name , ean, active);
        }

        public void ChangeActiveStatus(int id)
        {
            Product? product = _productRepository.GetOne(id);

            if (product == null)
                throw new ProductNotFoundException();

            product.Active = !product.Active;

            _productRepository.Update(product);
        }
    }
}
