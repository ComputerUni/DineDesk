using DineDesk.Business.Abstract;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DineDesk.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MenuTablesController(IMenuTableService _service) : ControllerBase
    {
        [HttpGet("MenuTableCount")]
        public async Task<IActionResult> GetMenuTableCount()
        {
            var value = await _service.GetMenuTableCount();
            return Ok(value);
        }
    }
}
