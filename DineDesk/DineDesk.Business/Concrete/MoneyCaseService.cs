using DineDesk.Business.Abstract;
using DineDesk.Business.Base;
using DineDesk.DataAccess.Repositories.MoneyCaseRepositories;
using DineDesk.Entity.Entities;

namespace DineDesk.Business.Concrete;

public class MoneyCaseService(IMoneyCaseRepository _repository) : IMoneyCaseService
{
    public Task<BaseResult<object>> CreateAsync(MoneyCase entity)
    {
        throw new NotImplementedException();
    }

    public Task<BaseResult<object>> DeleteAsync(MoneyCase entity)
    {
        throw new NotImplementedException();
    }

    public Task<BaseResult<List<MoneyCase>>> GetAllAsync()
    {
        throw new NotImplementedException();
    }

    public Task<BaseResult<MoneyCase>> GetByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public async Task<decimal> GetTotalMoneyCaseAmount()
    {
        return await _repository.TotalMoneyCaseAmount();
    }

    public Task<BaseResult<object>> UpdateAsync(MoneyCase entity)
    {
        throw new NotImplementedException();
    }
}
