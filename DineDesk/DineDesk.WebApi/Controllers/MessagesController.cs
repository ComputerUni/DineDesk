using AutoMapper;
using DineDesk.Business.Abstract;
using DineDesk.DTO.MessageDtos;
using DineDesk.Entity.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace DineDesk.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class MessagesController(IMessageService _service, UserManager<AppUser> _userManager, IMapper _mapper) : ControllerBase
    {
        private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        [HttpGet("users")]
        public async Task<IActionResult> GetChatUsers()
        {
            var currentId = CurrentUserId;
            var users = await _userManager.Users.AsNoTracking()
                .Where(u => u.Id != currentId && u.EmailConfirmed)
                .Select(u => new ChatUserDto
                {
                    Id = u.Id,
                    Name = u.Name,
                    Surname = u.Surname,
                    Username = u.UserName,
                    ImageUrl = u.ImageUrl
                }).ToListAsync();

            return Ok(users);
        }


        [HttpGet("history/{otherUserId}")]
        public async Task<IActionResult> GetConversationHistory(int otherUserId)
        {
            var result = await _service.GetConversationHistoryAsync(CurrentUserId, otherUserId);
            if(!result.IsSuccessful)
            {
                return BadRequest(result);
            }
            var mapped = _mapper.Map<List<ResultMessageDto>>(result.Data);
            return Ok(mapped);
        }

    }
}
