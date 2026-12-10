using Microsoft.AspNetCore.Mvc;
using PIDJunior.API.DTOs.Generic;
using PIDJunior.API.DTOs.Genre;
using PIDJunior.API.DTOs.Goodie;
using PIDJunior.API.DTOs.Manga;
using PIDJunior.API.Mappers;
using PIDJunior.BLL.Services;

namespace PIDJunior.API.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class MangaController : ControllerBase
    {

        private readonly MangaService _mangaService;
        public MangaController(MangaService mangaservice)
        {
            _mangaService = mangaservice;
        }
        [HttpPost("Add")]

        public ActionResult Add([FromBody] MangaAddFormDTO form)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }
            _mangaService.Add(form.ToManga() , form.SeriesId , form.AuthorsId , form.GenresId);
            return Created();
        }
        
        [HttpGet("Details/Admin/{id}")]
        public ActionResult GetOneForAdmin([FromRoute] int id)
        {
            MangaDetailsAdminDTO manga = _mangaService.GetOne(id).ToMangaDetailsAmdin();

            return Ok(manga);
        }
        [HttpGet("Details/{id}")]
        public ActionResult GetOne([FromRoute] int id)
        {
            MangaDetailsDTO manga = _mangaService.GetOne(id).ToMangaDetails();

            return Ok(manga);
        }
        [HttpGet("List-Mangas")]
        public ActionResult GetAll([FromQuery] int page = 1, string? author = null , string? genre = null , string? series = null)
        {
            List<MangaListDTO> mangas = _mangaService.GetAll(page, author,genre,series).Select(g => g.ToMangaListDTO()).ToList();
            int totalItems = _mangaService.GetCount();

            PaginatedListDTO<MangaListDTO> list = new PaginatedListDTO<MangaListDTO>
            {
                Items = mangas,
                CurrentPage = page,
                TotalItems = totalItems,
                TotalPages = (int)Math.Ceiling((double)totalItems / 20),
            };

            return Ok(list);
        }
        [HttpPut("Change-Active-Status/{id}")]
        public ActionResult ChangeActiveStatus([FromRoute] int id)
        {
            _mangaService.ChangeActiveStatus(id);

            return Ok();
        }
    }
}
