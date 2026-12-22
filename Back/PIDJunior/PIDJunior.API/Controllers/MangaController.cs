using Microsoft.AspNetCore.Mvc;
using PIDJunior.API.DTOs.GenericDTO;
using PIDJunior.API.DTOs.MangaDTO;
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
        
        [HttpGet("Admin/Details/{id}")]
        public ActionResult GetOneForAdmin([FromRoute] int id)
        {
            MangaDetailsAdminDTO manga = _mangaService.GetOne(id).ToMangaDetailsAdminDTO();

            return Ok(manga);
        }
        [HttpGet("Details/{id}")]
        public ActionResult GetOne([FromRoute] int id)
        {
            MangaDetailsDTO manga = _mangaService.GetOne(id).ToMangaDetails();

            return Ok(manga);
        }
        [HttpGet("List-Mangas")]
        public ActionResult GetAll([FromQuery] int page = 1, int limit = 20 ,string?name= null,string?isbn = null, string? genre = null , string? author = null)
        {
            List<MangaListDTO> mangas = _mangaService.GetAll(page, limit,name ,author,isbn,genre,true).Select(g => g.ToMangaListDTO()).ToList();
            int totalItems = _mangaService.GetCount(name,author,isbn,genre,true);

            PaginatedListDTO<MangaListDTO> list = new PaginatedListDTO<MangaListDTO>
            {
                Items = mangas,
                CurrentPage = page,
                TotalItems = totalItems,
                TotalPages = (int)Math.Ceiling((double)totalItems / 20),
            };

            return Ok(list);
        }
        [HttpGet("Admin/List-Mangas")]
        public ActionResult GetAllAdmin([FromQuery] int page = 1, int limit = 20, string? name = null, string? isbn = null, string? genre = null, string? author = null,bool active = true)
        {
            List<MangaListAdminDTO> mangas = _mangaService.GetAll(page, limit,name,author,isbn,genre, active).Select(g => g.ToMangaListAdminDTO()).ToList();
            int totalItems = _mangaService.GetCount(name, author, isbn, genre, active);

            PaginatedListDTO<MangaListAdminDTO> list = new PaginatedListDTO<MangaListAdminDTO>
            {
                Items = mangas,
                CurrentPage = page,
                TotalItems = totalItems,
                TotalPages = (int)Math.Ceiling((double)totalItems / 20),
            };

            return Ok(list);
        }
        [HttpGet("Carrousel")]
        public ActionResult GetCarrousel()
        {
            List<MangaCarrouselDTO> mangas = _mangaService.GetMangaCarrousel().Select(g => g.ToMangaCarrouselDTO()).ToList();

            return Ok(mangas);
        }
        [HttpPut("Change-Active-Status/{id}")]
        public ActionResult ChangeActiveStatus([FromRoute] int id)
        {
            _mangaService.ChangeActiveStatus(id);

            return Ok();
        }
    }
}
