using AutoMapper;
using DineDesk.Business.Abstract;
using DineDesk.DTO.BookingDtos;
using DineDesk.Entity.Entities;
using Microsoft.AspNetCore.Mvc;

namespace DineDesk.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingsController(IBookingService _service, IMapper _mapper) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> BookingList()
        {
            var result = await _service.GetAllAsync();
            if(!result.IsSuccessful)
            {
                return BadRequest(result);
            }
            var mappedValues = _mapper.Map<List<ResultBookingDto>>(result.Data);
            return Ok(mappedValues);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetBooking(int id)
        {
            var result = await _service.GetByIdAsync(id);
            if (!result.IsSuccessful)
            {
                return NotFound(result);
            }
            var mappedValue = _mapper.Map<UpdateBookingDto>(result.Data);
            return Ok(mappedValue);
        }

        [HttpPost]
        public async Task<IActionResult> CreateBooking(CreateBookingDto dto)
        {
            var booking = _mapper.Map<Booking>(dto);
            var result = await _service.CreateAsync(booking);
            return result.IsSuccessful ? Ok(result) : BadRequest(result);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateBooking(UpdateBookingDto dto)
        {
            var bookingResult = await _service.GetByIdAsync(dto.Id);
            if(!bookingResult.IsSuccessful || bookingResult is null)
            {
                return NotFound(bookingResult);
            }
            _mapper.Map(dto, bookingResult.Data);
            var updateResult = await _service.UpdateAsync(bookingResult.Data);
            return updateResult.IsSuccessful ? Ok(updateResult) : BadRequest(updateResult);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBooking(int id)
        {
            var result = await _service.GetByIdAsync(id);
            if(!result.IsSuccessful || result is null)
            {
                return NotFound(result);
            }
            var deleteResult = await _service.DeleteAsync(result.Data);
            return deleteResult.IsSuccessful ? Ok(deleteResult) : BadRequest(deleteResult);
        }
    }
}
