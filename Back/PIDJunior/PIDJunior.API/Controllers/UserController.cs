using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PIDJunior.API.DTOs.GenericDTO;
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

        [HttpPost("Register")]
        public ActionResult Register([FromBody] UserRegisterFormDTO form)
        {
            if (!ModelState.IsValid)
                return BadRequest();

            _userService.Register(form.ToUser());

            return Created();
        }

        [HttpPost("Login")]
        public ActionResult Login([FromBody] UserLoginFormDTO form)
        {
            if (!ModelState.IsValid)
                return BadRequest();

            User user = _userService.Login(form.Login, form.Password);

            string token = _authService.GenerateToken(user);

            return Ok(new { token });
        }

        [HttpGet("Admin/List-Users")]
        public ActionResult GetAllForAdmin([FromQuery] int page = 1, int limit = 20)
        {
            List<UserListAdminDTO> users = _userService.GetAll(page, limit).Select(u => u.ToUserListAdmin()).ToList();
            int totalItems = _userService.GetCount();

            PaginatedListDTO<UserListAdminDTO> list = new PaginatedListDTO<UserListAdminDTO>
            {
                Items = users,
                CurrentPage = page,
                TotalItems = totalItems,
                TotalPages = (int)Math.Ceiling((double)totalItems / 20),
            };

            return Ok(list);
        }

        [HttpPatch("Promote/{id}")]
        [Authorize(Roles = "Admin")]
        public ActionResult PromoteToAdmin([FromRoute] int id)
        {
            _userService.Promote(id);

            return Ok();
        }
    }
}
