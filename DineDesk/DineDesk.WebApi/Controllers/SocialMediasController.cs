using AutoMapper;
using DineDesk.Business.Abstract;
using DineDesk.DTO.ContactDtos;
using DineDesk.DTO.SocialMediaDtos;
using DineDesk.Entity.Entities;
using Microsoft.AspNetCore.Mvc;

namespace DineDesk.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SocialMediasController(ISocialMediaService _service, IMapper _mapper) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> SocialMediaList()
        {
            var result = await _service.GetAllAsync();
            if (!result.IsSuccessful)
            {
                return BadRequest(result);
            }
            var mappedValues = _mapper.Map<List<ResultSocialMediaDto>>(result.Data);
            return Ok(mappedValues);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetSocialMedia(int id)
        {
            var result = await _service.GetByIdAsync(id);
            if (!result.IsSuccessful)
            {
                return NotFound(result);
            }
            var mappedValue = _mapper.Map<UpdateSocialMediaDto>(result.Data);
            return Ok(mappedValue);
        }

        [HttpPost]
        public async Task<IActionResult> CreateSocialMedia(CreateSocialMediaDto dto)
        {
            var social = _mapper.Map<SocialMedia>(dto);
            var result = await _service.CreateAsync(social);
            return result.IsSuccessful ? Ok(result) : BadRequest(result);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateSocialMedia(UpdateSocialMediaDto dto)
        {
            var socialResult = await _service.GetByIdAsync(dto.Id);
            if (!socialResult.IsSuccessful || socialResult.Data is null)
            {
                return NotFound(socialResult);
            }
            _mapper.Map(dto, socialResult.Data);
            var updateResult = await _service.UpdateAsync(socialResult.Data);
            return updateResult.IsSuccessful ? Ok(updateResult) : BadRequest(updateResult);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSocialMedia(int id)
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
