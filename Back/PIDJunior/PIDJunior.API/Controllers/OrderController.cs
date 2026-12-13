using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PIDJunior.API.DTOs.OrderDTO;
using PIDJunior.API.Mappers;
using PIDJunior.BLL.Services;
using PIDJunior.DL.Entities;


namespace PIDJunior.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {

        private readonly OrderService _orderService;

        public OrderController(OrderService orderService)
        {
            _orderService = orderService;
        }
        [Authorize(Roles = "User")]
        [HttpPost("Add-Order")]
        public ActionResult AddOrder([FromBody] OrderAddFormDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest();

            int userId = int.Parse(User.FindFirstValue(ClaimTypes.Sid)!);

            _orderService.AddOrder(userId, dto.ToOrder());

            return Created();
        }

        [Authorize(Roles = "User")]
        [HttpGet("Get-All-Order")]
        public ActionResult getAllOrder(int userId)
        {
            List<OrderListDTO> ordersDTO = _orderService.GetAllOrder(userId).Select(x => x.ToOrderListDTO()).ToList();
            return Ok(ordersDTO);
        }

        [Authorize(Roles = "User")]
        [HttpGet("Get-Order-Details")]
        public ActionResult getOrderDetails(int orderid)
        {
            return Ok(_orderService.GetOrderDetailsById(orderid).ToOrderDetails());
        }

    }
}
