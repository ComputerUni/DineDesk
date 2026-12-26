using AutoMapper;
using DineDesk.Business.Abstract;
using DineDesk.DTO.ExpenseDtos;
using DineDesk.Entity.Entities;
using Microsoft.AspNetCore.Mvc;

namespace DineDesk.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExpensesController(IExpenseService _service, IMapper _mapper) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> ExpenseList()
        {
            var result = await _service.GetAllAsync();
            if(!result.IsSuccessful)
            {
                return BadRequest(result);
            }
            var mappedValues = _mapper.Map<List<ResultExpenseDto>>(result.Data);
            return Ok(mappedValues);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetExpense(int id)
        {
            var result = await _service.GetByIdAsync(id);
            if(!result.IsSuccessful)
            {
                return NotFound(result);
            }
            var mappedValue = _mapper.Map<UpdateExpenseDto>(result.Data);
            return Ok(mappedValue);
        }

        [HttpGet("AverageExpenseAmount")]
        public async Task<IActionResult> GetAverageExpenseAmount()
        {
            var result = await _service.GetAverageExpenseAmount();
            return Ok(result);
        }

        [HttpGet("LastExpenseAmount")]
        public async Task<IActionResult> GetLastExpenseAmount()
        {
            var result = await _service.GetLastExpenseAmount();
            return Ok(result);
        }

        [HttpGet("TodayExpenseAmount")]
        public async Task<IActionResult> GetTodayExpenseAmount()
        {
            var result = await _service.GetTodayExpenseAmount();
            return Ok(result);
        }

        [HttpGet("TotalExpenseAmount")]
        public async Task<IActionResult> GetTotalExpenseAmount()
        {
            var result = await _service.GetTotalExpenseAmount();
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateExpense(CreateExpenseDto dto)
        {
            var expense = _mapper.Map<Expense>(dto);
            var result = await _service.CreateAsync(expense);
            return result.IsSuccessful ? Ok(result) : BadRequest(result);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateExpense(UpdateExpenseDto dto)
        {
            var expenseResult = await _service.GetByIdAsync(dto.Id);
            if(!expenseResult.IsSuccessful || expenseResult.Data is null)
            {
                return NotFound(expenseResult);
            }
            _mapper.Map(dto, expenseResult.Data);
            var updateResult = await _service.UpdateAsync(expenseResult.Data);
            return updateResult.IsSuccessful ? Ok(updateResult) : BadRequest(updateResult);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteExpense(int id)
        {
            var result = await _service.GetByIdAsync(id);
            if(!result.IsSuccessful || result.Data is null)
            {
                return NotFound(result);
            }
            var deleteResult = await _service.DeleteAsync(result.Data);
            return deleteResult.IsSuccessful ? Ok(deleteResult) : BadRequest(deleteResult); 
        }
    }
}
