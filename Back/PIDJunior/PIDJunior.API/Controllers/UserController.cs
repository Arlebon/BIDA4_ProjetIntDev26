using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PIDJunior.API.DTOs.UserDTO;
using PIDJunior.API.Mappers;
using PIDJunior.API.Services;
using PIDJunior.BLL.Services;
using PIDJunior.DL.Entities;

namespace PIDJunior.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly UserService _userService;
        private readonly AuthService _authService;

        public UserController(UserService userService, AuthService authService)
        {
            _userService = userService;
            _authService = authService;
        }

        [HttpPost("register")]
        public ActionResult Register([FromBody] UserRegisterFormDTO form)
        {
            if (!ModelState.IsValid)
                return BadRequest();

            _userService.Register(form.ToUser());

            return Created();
        }

        [HttpPost("login")]
        public ActionResult Login([FromBody] UserLoginFormDTO form)
        {
            if (!ModelState.IsValid)
                return BadRequest();

            User user = _userService.Login(form.Login, form.Password);

            string token = _authService.GenerateToken(user);

            return Ok(new { token });
        }

        [HttpGet("test")]
        [Authorize(Roles = "Admin")]
        public ActionResult Test()
        {
            return Ok("Test");
        }
    }
}
