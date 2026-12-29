using AutoMapper;
using DineDesk.Business.Abstract;
using DineDesk.DTO.BasketDtos;
using DineDesk.Entity.Entities;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace DineDesk.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BasketsController(IBasketService _service, IMapper _mapper) : ControllerBase
    {
        [HttpGet("{id}")]
        public async Task<IActionResult> GetBasketByMenuTableNumber(int id)
        {
            var result = await _service.GetBasketByMenuTableNumber(id);
            if (!result.IsSuccessful)
            {
                return BadRequest(result);
            }
            var mappedValues = _mapper.Map<List<ResultBasketDto>>(result.Data);
            return Ok(mappedValues);
        }

        [HttpPost]
        public async Task<IActionResult> CreateBasket(CreateBasketDto dto)
        {
            var basket = _mapper.Map<Basket>(dto);
            var result = await _service.AddToBasket(basket);
            return result.IsSuccessful ? Ok(result) : BadRequest(result);
        }

        [HttpPost("IncreaseCount/{id}")]
        public async Task<IActionResult> IncreaseCount(int id)
        {
            var result = await _service.IncreaseCount(id);
            return result.IsSuccessful ? Ok(result) : BadRequest(result);
        }

        [HttpPost("DecreaseCount/{id}")]
        public async Task<IActionResult> DecreaseCount(int id)
        {
            var result = await _service.DecreaseCount(id);
            return result.IsSuccessful ? Ok(result) : BadRequest(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBasket(int id)
        {
            var result = await _service.RemoveBasketItem(id);
            return result.IsSuccessful ? Ok(result) : BadRequest(result);
        }
    }
}
