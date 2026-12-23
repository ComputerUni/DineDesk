using AutoMapper;
using DineDesk.Business.Abstract;
using DineDesk.DTO.FeatureDtos;
using DineDesk.Entity.Entities;
using Microsoft.AspNetCore.Mvc;

namespace DineDesk.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FeaturesController(IFeatureService _service, IMapper _mapper) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> FeatureList()
        {
            var result = await _service.GetAllAsync();
            if (!result.IsSuccessful)
            {
                return BadRequest(result);
            }
            var mappedValues = _mapper.Map<List<ResultFeatureDto>>(result.Data);
            return Ok(mappedValues);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetFeature(int id)
        {
            var result = await _service.GetByIdAsync(id);
            if (!result.IsSuccessful)
            {
                return NotFound(result);
            }
            var mappedValue = _mapper.Map<UpdateFeatureDto>(result.Data);
            return Ok(mappedValue);
        }

        [HttpPost]
        public async Task<IActionResult> CreateFeature(CreateFeatureDto dto)
        {
            var feature = _mapper.Map<Feature>(dto);
            var result = await _service.CreateAsync(feature);
            return result.IsSuccessful ? Ok(result) : BadRequest(result);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateFeature(UpdateFeatureDto dto)
        {
            var featureResult = await _service.GetByIdAsync(dto.Id);
            if (!featureResult.IsSuccessful || featureResult.Data is null)
            {
                return NotFound(featureResult);
            }
            _mapper.Map(dto, featureResult.Data);
            var updateResult = await _service.UpdateAsync(featureResult.Data);
            return updateResult.IsSuccessful ? Ok(updateResult) : BadRequest(updateResult);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFeature(int id)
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
