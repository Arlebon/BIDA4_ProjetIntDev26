using Microsoft.AspNetCore.Mvc;
using PIDJunior.API.DTOs.AuthorDTO;
using PIDJunior.API.DTOs.GenreDTO;
using PIDJunior.BLL.Services;
using PIDJunior.API.Mappers;
namespace PIDJunior.API.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class AuthorController : ControllerBase
    {
        private readonly AuthorService _authorService;
        public AuthorController(AuthorService authorservice)
        {
            _authorService = authorservice;
        }

        [HttpPost("Add")]

        public ActionResult Add([FromBody] AuthorAddFormDTO form)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }
            _authorService.Add(form.ToAuthor());
            return Created();
        }


        [HttpGet("List-Author")]

        public ActionResult GetAll([FromQuery] string?filter)
        {
           return Ok(_authorService.GetAll(filter).Select(x => x.ToAuthorListDTO()));
        }
    }
}
