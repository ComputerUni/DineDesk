using AutoMapper;
using DineDesk.Business.Abstract;
using DineDesk.DTO.NotificationDtos;
using Microsoft.AspNetCore.Mvc;

namespace DineDesk.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotificationsController(INotificationService _service, IMapper _mapper) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> NotificationList()
        {
            var result = await _service.GetAllAsync();
            if(!result.IsSuccessful)
            {
                return BadRequest(result);
            }
            var mappedValues = _mapper.Map<List<ResultNotificationDto>>(result.Data);
            return Ok(mappedValues);
        }

        [HttpGet("NotificationCountByStatusFalse")]
        public async Task<IActionResult> GetNotificationCountByStatusFalse()
        {
            var result = await _service.NotificationCountByStatusFalse();
            return Ok(result);
        }
    }
}
