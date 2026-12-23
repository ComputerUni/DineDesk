using AutoMapper;
using DineDesk.Business.Abstract;
using DineDesk.DTO.ContactDtos;
using DineDesk.DTO.TestimonialDtos;
using DineDesk.Entity.Entities;
using Microsoft.AspNetCore.Mvc;

namespace DineDesk.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestimonialsController(ITestimonialService _service, IMapper _mapper) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> TestimonialList()
        {
            var result = await _service.GetAllAsync();
            if (!result.IsSuccessful)
            {
                return BadRequest(result);
            }
            var mappedValues = _mapper.Map<List<ResultTestimonialDto>>(result.Data);
            return Ok(mappedValues);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetTestimonial(int id)
        {
            var result = await _service.GetByIdAsync(id);
            if (!result.IsSuccessful)
            {
                return NotFound(result);
            }
            var mappedValue = _mapper.Map<UpdateTestimonialDto>(result.Data);
            return Ok(mappedValue);
        }

        [HttpPost]
        public async Task<IActionResult> CreateTestimonial(CreateTestimonialDto dto)
        {
            var testimonial = _mapper.Map<Testimonial>(dto);
            var result = await _service.CreateAsync(testimonial);
            return result.IsSuccessful ? Ok(result) : BadRequest(result);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateTestimonial(UpdateTestimonialDto dto)
        {
            var testimonialResult = await _service.GetByIdAsync(dto.Id);
            if (!testimonialResult.IsSuccessful || testimonialResult.Data is null)
            {
                return NotFound(testimonialResult);
            }
            _mapper.Map(dto, testimonialResult.Data);
            var updateResult = await _service.UpdateAsync(testimonialResult.Data);
            return updateResult.IsSuccessful ? Ok(updateResult) : BadRequest(updateResult);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTestimonial(int id)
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
