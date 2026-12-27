using AutoMapper;
using DineDesk.Business.Abstract;
using DineDesk.DTO.OrderDetailDtos;
using DineDesk.DTO.OrderDtos;
using Microsoft.AspNetCore.Mvc;

namespace DineDesk.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController(IOrderService _service, IOrderDetailService _detailService, IMapper _mapper) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> OrderList()
        {
            var result = await _service.GetAllAsync();
            if (!result.IsSuccessful)
            {
                return BadRequest(result);
            }
            var mappedValues = _mapper.Map<List<ResultOrderDto>>(result.Data);
            return Ok(mappedValues);
        }

        [HttpGet("{id}/details")]
        public async Task<IActionResult> GetOrderDetailsByOrderId(int id)
        {
            var values = await _detailService.GetOrderDetailsByOrderIdAsync(id);
            var mappedValues = _mapper.Map<List<ResultOrderDetailDto>>(values);
            return Ok(mappedValues);
        }

        [HttpGet("TotalOrder")]
        public async Task<IActionResult> GetTotalOrderCount()
        {
            var value = await _service.GetTotalOrderCount();
            return Ok(value);
        }

        [HttpGet("ActiveOrder")]
        public async Task<IActionResult> GetActiveOrderCount()
        {
            var value = await _service.GetActiveOrderCount();
            return Ok(value);
        }

        [HttpGet("LastOrder")]
        public async Task<IActionResult> GetLastOrderPrice()
        {
            var value = await _service.GetLastOrderPrice();
            return Ok(value);
        }

        [HttpGet("TodayTotalPrice")]
        public async Task<IActionResult> GetTodayTotalPrice()
        {
            var value = await _service.GetTodayTotalPrice();
            return Ok(value);
        }


    }
}
