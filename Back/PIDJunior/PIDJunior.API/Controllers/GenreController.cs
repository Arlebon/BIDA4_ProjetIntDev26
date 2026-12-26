using Microsoft.AspNetCore.Mvc;
using PIDJunior.API.DTOs.GenreDTO;
using PIDJunior.BLL.Services;
using PIDJunior.API.Mappers;
using PIDJunior.DL.Entities;
namespace PIDJunior.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GenreController : ControllerBase
    {

        private readonly GenreService _genreService;
        public GenreController(GenreService genreservice)
        {
            _genreService = genreservice;
        }

        [HttpPost("Add")]

        public ActionResult Add([FromBody] GenreAddFormDTO form)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }
            _genreService.Add(form.ToGenre());
            return Created();
        }

        [HttpGet("List-Genres")]

        public ActionResult GetAll([FromQuery] string? filter)
        {
            return Ok(_genreService.GetAll(filter).Select(x => x.ToGenreListDTO() ));
        }

    }
}
