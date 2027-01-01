using DineDesk.Business.Abstract;
using DineDesk.DTO.UserDtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DineDesk.WebApi.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController(IUserService _service) : ControllerBase
    {
        private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            var result = await _service.GetProfileAsync(CurrentUserId);
            return result.IsSuccessful ? Ok(result) : BadRequest(result);
        }

        [HttpPut("profile")]
        public async Task<IActionResult> UpdateProfile(UpdateProfileDto dto)
        {
            var result = await _service.UpdateProfileAsync(CurrentUserId, dto);
            return result.IsSuccessful ? Ok(result) : BadRequest(result);
        }

        [HttpPost("change-password")]
        public async Task<IActionResult> ChangePassword(ChangePasswordDto dto)
        {
            var result = await _service.ChangePasswordAsync(CurrentUserId, dto);
            return result.IsSuccessful ? Ok(result) : BadRequest(result);
        }
    }
}
