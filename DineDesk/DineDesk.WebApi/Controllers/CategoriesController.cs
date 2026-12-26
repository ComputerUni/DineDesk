using AutoMapper;
using DineDesk.Business.Abstract;
using DineDesk.DTO.CategoryDtos;
using DineDesk.Entity.Entities;
using Microsoft.AspNetCore.Mvc;

namespace DineDesk.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController(ICategoryService _service, IMapper _mapper) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> CategoryList()
        {
            var result = await _service.GetAllAsync();
            if (!result.IsSuccessful)
            {
                return BadRequest(result);
            }
            var mappedValues = _mapper.Map<List<ResultCategoryDto>>(result.Data);
            return Ok(mappedValues);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCategory(int id)
        {
            var result = await _service.GetByIdAsync(id);
            if (!result.IsSuccessful)
            {
                return NotFound(result);
            }
            var mappedValue = _mapper.Map<UpdateCategoryDto>(result.Data);
            return Ok(mappedValue);
        }

        [HttpGet("(CategoryCount)")]
        public async Task<IActionResult> GetCategoryCount()
        {
            var result = await _service.GetCategoryCountAsync();
            return Ok(result);
        }

        [HttpGet("(ActiveCategoryCount)")]
        public async Task<IActionResult> GetActiveCategoryCount()
        {
            var result = await _service.GetActiveCategoryCount();
            return Ok(result);
        }

        [HttpGet("(PassiveCategoryCount)")]
        public async Task<IActionResult> GetPassiveCategoryCount()
        {
            var result = await _service.GetPassiveCategoryCount();
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateCategory(CreateCategoryDto dto)
        {
            var category = _mapper.Map<Category>(dto);
            var result = await _service.CreateAsync(category);
            return result.IsSuccessful ? Ok(result) : BadRequest(result);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateCategory(UpdateCategoryDto dto)
        {
            var categoryResult = await _service.GetByIdAsync(dto.Id);
            if (!categoryResult.IsSuccessful || categoryResult.Data is null)
            {
                return NotFound(categoryResult);
            }
            _mapper.Map(dto, categoryResult.Data);
            var updateResult = await _service.UpdateAsync(categoryResult.Data);
            return updateResult.IsSuccessful ? Ok(updateResult) : BadRequest(updateResult);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategory(int id)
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
