using DineDesk.Business.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace DineDesk.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MoneyCasesController(IMoneyCaseService _service) : ControllerBase
    {
        [HttpGet("TotalMoneyCaseAmount")]
        public async Task<IActionResult> GetTotalMoneyCaseAmount()
        {
            var values = await _service.GetTotalMoneyCaseAmount();
            return Ok(values);
        }
    }
}
