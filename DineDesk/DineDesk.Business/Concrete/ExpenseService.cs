using DineDesk.Business.Abstract;
using DineDesk.Business.Base;
using DineDesk.DataAccess.Repositories.ExpenseRepositories;
using DineDesk.DataAccess.UnitOfWorks;
using DineDesk.Entity.Entities;

namespace DineDesk.Business.Concrete;

public class ExpenseService(IExpenseRepository _repository, IUnitOfWork _unitOfWork) : IExpenseService
{
    public async Task<BaseResult<object>> CreateAsync(Expense entity)
    {
        await _repository.CreateAsync(entity);
        await _unitOfWork.SaveChangesAsync();
        return BaseResult<object>.Success(entity);
    }

    public async Task<BaseResult<object>> DeleteAsync(Expense entity)
    {
        _repository.Delete(entity);
        await _unitOfWork.SaveChangesAsync();
        return BaseResult<object>.Success("Gider bilgisi başarıyla silindi.");
    }

    public async Task<BaseResult<List<Expense>>> GetAllAsync()
    {
        var values = await _repository.GetAllAsync();
        return BaseResult<List<Expense>>.Success(values);
    }

    public async Task<decimal> GetAverageExpenseAmount()
    {
        return await _repository.GetAverageExpenseAmount();
    }

    public async Task<BaseResult<Expense>> GetByIdAsync(int id)
    {
        var value = await _repository.GetByIdAsync(id);
        if(value is null)
        {
            return BaseResult<Expense>.Fail("Bu ID'ye ait gider bilgisi bulunamadı.");
        }

        return BaseResult<Expense>.Success(value);
    }

    public async Task<decimal> GetLastExpenseAmount()
    {
        return await _repository.GetLastExpenseAmount();
    }

    public async Task<decimal> GetTodayExpenseAmount()
    {
        return await _repository.GetTodayExpenseAmount();
    }

    public async Task<decimal> GetTotalExpenseAmount()
    {
        return await _repository.GetTotalExpenseAmount();
    }

    public async Task<BaseResult<object>> UpdateAsync(Expense entity)
    {
        var expense = await _repository.GetByIdAsync(entity.Id);
        if (expense is null)
        {
            return BaseResult<object>.Fail("Bu ID'ye ait gider bilgisi bulunamadı.");
        }
        _repository.Update(entity);
        await _unitOfWork.SaveChangesAsync();
        return BaseResult<object>.Success("Gider bilgisi başarıyla güncellendi");
    }
}
