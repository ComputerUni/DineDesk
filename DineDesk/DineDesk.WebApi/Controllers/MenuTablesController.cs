using AutoMapper;
using DineDesk.Business.Abstract;
using DineDesk.DTO.MenuTableDtos;
using DineDesk.Entity.Entities;
using Microsoft.AspNetCore.Mvc;

namespace DineDesk.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MenuTablesController(IMenuTableService _service, IMapper _mapper) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> MenuTableList()
        {
            var result = await _service.GetAllAsync();
            if(!result.IsSuccessful)
            {
                return BadRequest(result);
            }
            var mappedValues = _mapper.Map<List<ResultMenuTableDto>>(result.Data);
            return Ok(mappedValues);
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetMenuTable(int id)
        {
            var result = await _service.GetByIdAsync(id);
            if (!result.IsSuccessful)
            {
                return NotFound(result);
            }
            var mappedValue = _mapper.Map<UpdateMenuTableDto>(result.Data);
            return Ok(mappedValue);
        }

        [HttpPost]
        public async Task<IActionResult> CreateMenuTable(CreateMenuTableDto dto)
        {
            var menuTable = _mapper.Map<MenuTable>(dto);
            var result = await _service.CreateAsync(menuTable);
            return result.IsSuccessful ? Ok(result) : BadRequest(result);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateMenuTable(UpdateMenuTableDto dto)
        {
            var menuTableResult = await _service.GetByIdAsync(dto.Id);
            if (!menuTableResult.IsSuccessful || menuTableResult.Data is null)
            {
                return NotFound(menuTableResult);
            }
            _mapper.Map(dto, menuTableResult.Data);
            var updateResult = await _service.UpdateAsync(menuTableResult.Data);
            return updateResult.IsSuccessful ? Ok(updateResult) : BadRequest(updateResult);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMenuTable(int id)
        {
            var result = await _service.GetByIdAsync(id);
            if (!result.IsSuccessful || result.Data is null)
            {
                return NotFound(result);
            }
            var deleteResult = await _service.DeleteAsync(result.Data);
            return deleteResult.IsSuccessful ? Ok(deleteResult) : BadRequest(deleteResult);
        }

        [HttpGet("GetMenuTableWithBasketsById/{id}")]
        public async Task<IActionResult> GetMenuTableWithBasketsById(int id)
        {
            var result = await _service.GetMenuTableWithBasketsByIdAsync(id);
            if (!result.IsSuccessful || result.Data is null)
            {
                return NotFound(result);
            }
            var mappedValues = _mapper.Map<GetMenuTableByIdDto>(result.Data);
            return Ok(mappedValues);
        } 

        [HttpGet("MenuTableCount")]
        public async Task<IActionResult> GetMenuTableCount()
        {
            var value = await _service.GetMenuTableCount();
            return Ok(value);
        }
    }
}
