using DineDesk.Business.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace DineDesk.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController(IOrderService _service) : ControllerBase
    {
        [HttpGet("TotalOrder")]
        public async Task<IActionResult> GetTotalOrderCount()
        {
            var value = await _service.GetTotalOrderCount();
            return Ok(value);
        }

        [HttpGet("ActiveOrder")]
        public async Task<IActionResult> GetActiveOrderCount()
        {
            var value = await _service.GetActiveOrderCount();
            return Ok(value);
        }

        [HttpGet("LastOrder")]
        public async Task<IActionResult> GetLastOrderPrice()
        {
            var value = await _service.GetLastOrderPrice();
            return Ok(value);
        }
    }
}
