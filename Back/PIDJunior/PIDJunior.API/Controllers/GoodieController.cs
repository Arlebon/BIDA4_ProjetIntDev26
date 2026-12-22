using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PIDJunior.API.DTOs.GenericDTO;
using PIDJunior.API.DTOs.GoodieDTO;
using PIDJunior.API.Mappers;
using PIDJunior.BLL.Services;
using PIDJunior.DL.Entities;
using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography.X509Certificates;

namespace PIDJunior.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GoodieController : ControllerBase
    {
        private readonly GoodieService _goodieService;

        public GoodieController(GoodieService goodieService)
        {
            _goodieService = goodieService;
        }

        [HttpPost("Add")]
        public ActionResult Add([FromForm] GoodieAddDTO form)
        {
            if (!ModelState.IsValid)
                return BadRequest();
            
            _goodieService.Add(form.ToGoodie(), form.IdType, form.Image);

            return Created();
        }

        [HttpGet("Admin/Details/{id}")]
        public ActionResult GetOneForAdmin([FromRoute] int id)
        {
            GoodieDetailsAdminDTO goodie = _goodieService.GetOneForAdmin(id).ToGoodieDetailsAdmin();

            return Ok(goodie);
        }

        [HttpGet("Details/{id}")]
        public ActionResult GetOne([FromRoute] int id)
        {
            GoodieDetailsDTO goodie = _goodieService.GetOne(id).ToGoodieDetails();

            return Ok(goodie);
        }

        [HttpGet("List-Goodies")]
        public ActionResult GetAll([FromQuery] int page = 1, int limit = 20, string? name = null, string? ean = null)
        {
            List<GoodieListDTO> goodies = _goodieService.GetAll(page, limit, name, ean, true).Select(g => g.ToGoodieList()).ToList();
            int totalItems = _goodieService.GetCount(name, ean, true);

            PaginatedListDTO<GoodieListDTO> list = new PaginatedListDTO<GoodieListDTO>
            {
                Items = goodies,
                CurrentPage = page,
                TotalItems = totalItems,
                TotalPages = (int)Math.Ceiling((double) totalItems / 20),
            };

            return Ok(list);
        }

        [HttpGet("Admin/List-Goodies")]
        public ActionResult GetAllForAdmin([FromQuery] int page = 1, int limit = 20, string? name = null, string? ean = null, bool active = true)
        {
            List<GoodieListAdminDTO> goodies = _goodieService.GetAll(page, limit, name, ean, active).Select(g => g.ToGoodieListAdmin()).ToList();
            int totalItems = _goodieService.GetCount(name, ean, active);

            PaginatedListDTO<GoodieListAdminDTO> list = new PaginatedListDTO<GoodieListAdminDTO>
            {
                Items = goodies,
                CurrentPage = page,
                TotalItems = totalItems,
                TotalPages = (int)Math.Ceiling((double)totalItems / 20),
            };

            return Ok(list);
        }
        [HttpGet("Carrousel")]
        public ActionResult GetCarrousel()
        {
            List<GoodieCarrouselDTO> goodies = _goodieService.GetGoodieCarrousel().Select(g => g.ToGoodieCarrousel()).ToList();

            return Ok(goodies);
        }
        [HttpPatch("Change-Active-Status/{id}")]
        public ActionResult ChangeActiveStatus([FromRoute] int id)
        {
            _goodieService.ChangeActiveStatus(id);

            return Ok();
        }

        [HttpPatch("Update/{id}")]
        public ActionResult Update([FromRoute] int id, [FromForm] GoodieUpdateDTO form)
        {
            if (!ModelState.IsValid)
                return BadRequest();

            Goodie goodie = _goodieService.GetOneForAdmin(id);

            goodie.MergeGoodieUpdateDTO(form);

            _goodieService.Update(goodie, form.IdType, form.Image);

            return Ok();
        }
    }
}
