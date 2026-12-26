using Microsoft.AspNetCore.Mvc;
using PIDJunior.BLL.Services;
using PIDJunior.API.Mappers;
using PIDJunior.API.DTOs.SeriesDTO;

namespace PIDJunior.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SeriesController : ControllerBase
    {
        private readonly SeriesService _seriesService;
        public SeriesController(SeriesService seriesService)
        {
            _seriesService = seriesService;
        }

        [HttpPost("Add")]
        public ActionResult Add([FromBody] SeriesAddFormDTO form)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }
            _seriesService.Add(form.ToSeries());
            return Created();
        }


        [HttpGet("List-Series")]

        public ActionResult GetAll([FromQuery] string? filter)
        {
            return Ok(_seriesService.GetAll(filter).Select(x => x.ToSeriesListDTO()));
        }
    }
}
