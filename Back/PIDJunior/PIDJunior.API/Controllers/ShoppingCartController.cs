using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PIDJunior.API.DTOs.ShoppingCartDTO;
using PIDJunior.API.DTOs.ShoppingCartProductDTO;
using PIDJunior.API.Mappers;
using PIDJunior.BLL.Services;
using PIDJunior.DL.Entities;
using System.Security.Claims;

namespace PIDJunior.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ShoppingCartController : ControllerBase
    {
        private readonly ShoppingCartService _shoppingCartService;

        public ShoppingCartController(ShoppingCartService shoppingCartService)
        {
            _shoppingCartService = shoppingCartService;
        }

        [Authorize(Roles = "User")]
        [HttpGet("Details")]
        public ActionResult GetOneByUserId()
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.Sid)!);

            ShoppingCart? cart = _shoppingCartService.GetOneByUserId(userId);
            ShoppingCartDetailsDTO cartDto;

            if (cart != null)
                cartDto = cart.ToShoppingCartDetails();
            else
                cartDto = new ShoppingCartDetailsDTO();

            return Ok(cartDto);
        }

        [Authorize(Roles = "User")]
        [HttpPost("Modify-Product")]
        public ActionResult AddOrUpdateProduct([FromBody] ShoppingCartProductDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest();

            int userId = int.Parse(User.FindFirstValue(ClaimTypes.Sid)!);

            _shoppingCartService.AddOrUpdateProduct(userId, dto.ToShoppingCartProduct());

            return Created();
        }

        [Authorize(Roles = "User")]
        [HttpDelete("Remove-Product/{productId}")]
        public ActionResult RemoveProduct([FromRoute] int productId)
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.Sid)!);

            _shoppingCartService.RemoveProduct(userId, productId);

            return Ok();
        }

        [Authorize(Roles = "User")]
        [HttpDelete("Delete-Cart")]
        public ActionResult DeleteCart()
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.Sid)!);

            _shoppingCartService.DeleteCart(userId);

            return Ok();
        }
    }
}
