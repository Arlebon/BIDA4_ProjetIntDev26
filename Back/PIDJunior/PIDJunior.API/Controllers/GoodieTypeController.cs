using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PIDJunior.API.DTOs.GoodieTypeDTO;
using PIDJunior.API.Mappers;
using PIDJunior.BLL.Services;

namespace PIDJunior.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GoodieTypeController : ControllerBase
    {
        private readonly GoodieTypeService _goodieTypeService;

        public GoodieTypeController(GoodieTypeService goodieTypeService)
        {
            _goodieTypeService = goodieTypeService;
        }

        [HttpPost("Add")]
        public ActionResult Add([FromBody] GoodieTypeAddDTO form)
        {
            if (!ModelState.IsValid)
                return BadRequest();

            _goodieTypeService.Add(form.ToGoodieType());

            return Created();
        }

        [HttpGet("List-Goodie-Type")]
        public ActionResult GetAll([FromQuery] string? filter)
        {
            List<GoodieTypeListDTO> types = _goodieTypeService.GetAll(filter).Select(gt => gt.ToGoodieTypeList()).ToList();

            return Ok(types);
        }
    }
}
