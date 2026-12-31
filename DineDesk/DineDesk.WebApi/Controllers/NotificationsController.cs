using AutoMapper;
using DineDesk.Business.Abstract;
using DineDesk.DTO.CategoryDtos;
using DineDesk.DTO.NotificationDtos;
using DineDesk.Entity.Entities;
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

        [HttpGet("AllNotificationByFalse")]
        public async Task<IActionResult> GetAllNotificationByFalse()
        {
            var result = await _service.GetAllNotificationByFalse();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetNotification(int id)
        {
            var result = await _service.GetByIdAsync(id);
            if (!result.IsSuccessful)
            {
                return NotFound(result);
            }
            var mappedValue = _mapper.Map<UpdateNotificationDto>(result.Data);
            return Ok(mappedValue);
        }

        [HttpGet("NotificationStatusChangeToTrue/{id}")]
        public async Task<IActionResult> NotificationStatusChangeToTrue(int id)
        {
            var result = await _service.NotificationStatusChangeToTrue(id);
            return result.IsSuccessful ? Ok(result) : BadRequest(result);
        }

        [HttpGet("NotificationStatusChangeToFalse/{id}")]
        public async Task<IActionResult> NotificationStatusChangeToFalse(int id)
        {
            var result = await _service.NotificationStatusChangeToFalse(id);
            return result.IsSuccessful ? Ok(result) : BadRequest(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateNotification(CreateNotificationDto dto)
        {
            var notification = _mapper.Map<Notification>(dto);
            notification.Status = false;
            notification.Date = DateTime.Now;
            var result = await _service.CreateAsync(notification);
            return result.IsSuccessful ? Ok(result) : BadRequest(result);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateNotification(UpdateNotificationDto dto)
        {
            var notificationResult = await _service.GetByIdAsync(dto.Id);
            if (!notificationResult.IsSuccessful || notificationResult.Data is null)
            {
                return NotFound(notificationResult);
            }
            _mapper.Map(dto, notificationResult.Data);
            var updateResult = await _service.UpdateAsync(notificationResult.Data);
            return updateResult.IsSuccessful ? Ok(updateResult) : BadRequest(updateResult);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteNotification(int id)
        {
            var result = await _service.GetByIdAsync(id);
            if (!result.IsSuccessful || result.Data is null)
            {
                return NotFound(result);
            }
            var deleteResult = await _service.DeleteAsync(result.Data);
            return deleteResult.IsSuccessful ? Ok(deleteResult) : BadRequest(deleteResult);
        }
    }
}
