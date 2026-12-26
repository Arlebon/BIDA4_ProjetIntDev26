using Microsoft.AspNetCore.Mvc;
using PIDJunior.API.DTOs.GenericDTO;
using PIDJunior.API.DTOs.ProductDTO;
using PIDJunior.API.Mappers;
using PIDJunior.BLL.Enums;
using PIDJunior.BLL.Services;

namespace PIDJunior.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private ProductService _productService;

        public ProductController(ProductService productService)
        {
            _productService = productService;
        }

        [HttpGet("Admin/List-Product")]
        public ActionResult GetAll([FromQuery] int page = 1, int limit = 20, string? name = null, string? ean = null , ProductType? type = null , bool active = true)
        {
            List<ProductAdminListDTO> product = _productService.GetAllProductAdmin(page, limit, name, ean, type, active).Select(g => g.ToProductListAdmin()).ToList();
            int totalItems = _productService.GetCount(name, ean,type,active);

            PaginatedListDTO<ProductAdminListDTO> list = new PaginatedListDTO<ProductAdminListDTO>
            {
                Items = product,
                CurrentPage = page,
                TotalItems = totalItems,
                TotalPages = (int)Math.Ceiling((double)totalItems / 20),
            };
            return Ok(list);
        }

        [HttpPatch("Change-Active-Status/{id}")]
        public ActionResult ChangeActiveStatus([FromRoute] int id)
        {
            _productService.ChangeActiveStatus(id);

            return Ok();
        }
    }
}
