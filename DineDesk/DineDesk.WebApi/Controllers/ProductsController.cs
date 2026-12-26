using AutoMapper;
using DineDesk.Business.Abstract;
using DineDesk.DTO.ProductDtos;
using DineDesk.Entity.Entities;
using Microsoft.AspNetCore.Mvc;

namespace DineDesk.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController(IProductService _service, IMapper _mapper) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> ProductList()
        {
            var result = await _service.GetAllAsync();
            if (!result.IsSuccessful)
            {
                return BadRequest(result);
            }
            var mappedValues = _mapper.Map<List<ResultProductDto>>(result.Data);
            return Ok(mappedValues);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetProduct(int id)
        {
            var result = await _service.GetByIdAsync(id);
            if (!result.IsSuccessful)
            {
                return NotFound(result);
            }
            var mappedValue = _mapper.Map<UpdateProductDto>(result.Data);
            return Ok(mappedValue);
        }

        [HttpGet("(ProductCount)")]
        public async Task<IActionResult> GetCategoryCount()
        {
            var result = await _service.GetProductCountAsync();
            return Ok(result);
        }

        [HttpGet("(ProductCountByPizza)")]
        public async Task<IActionResult> GetProductCountByPizza()
        {
            var result = await _service.GetProductCountByCategoryNamePizza();
            return Ok(result);
        }

        [HttpGet("(ProductCountByHamburger)")]
        public async Task<IActionResult> GetProductCountByHamburger()
        {
            var result = await _service.GetProductCountByCategoryNameHamburger();
            return Ok(result);
        }

        [HttpGet("ProductListWithCategory")]
        public async Task<IActionResult> ProductListWithCategory()
        {
            var result = await _service.GetProductsWithCategories();
            if (!result.IsSuccessful)
            {
                return BadRequest(result);
            }
            var mappedValues = _mapper.Map<List<ResultProductWithCategoryDto>>(result.Data);
            return Ok(mappedValues);
        }

        [HttpGet("(GetAverageProductPrice)")]
        public async Task<IActionResult> GetAverageProductPrice()
        {
            var result = await _service.GetAverageProductPrice();
            return Ok(result);
        }

        [HttpGet("(GetProductNameByMaxPrice)")]
        public async Task<IActionResult> GetProductNameByMaxPrice()
        {
            var result = await _service.GetProductNameByMaxPrice();
            return Ok(result);
        }

        [HttpGet("(GetProductNameByMinPrice)")]
        public async Task<IActionResult> GetProductNameByMinPrice()
        {
            var result = await _service.GetProductNameByMinPrice();
            return Ok(result);
        }

        [HttpGet("(GetAverageHamburgerPrice)")]
        public async Task<IActionResult> GetAverageHamburgerPrice()
        {
            var result = await _service.GetAverageHamburgerPrice();
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateProduct(CreateProductDto dto)
        {
            var product = _mapper.Map<Product>(dto);
            var result = await _service.CreateAsync(product);
            return result.IsSuccessful ? Ok(result) : BadRequest(result);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateProduct(UpdateProductDto dto)
        {
            var productResult = await _service.GetByIdAsync(dto.Id);
            if (!productResult.IsSuccessful || productResult.Data is null)
            {
                return NotFound(productResult);
            }
            _mapper.Map(dto, productResult.Data);
            var updateResult = await _service.UpdateAsync(productResult.Data);
            return updateResult.IsSuccessful ? Ok(updateResult) : BadRequest(updateResult);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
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
