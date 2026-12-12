using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PIDJunior.API.DTOs.ShoppingCartDTO;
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
        [HttpGet]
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
    }
}
