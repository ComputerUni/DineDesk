using DineDesk.Business.Abstract;
using DineDesk.Business.Base;
using DineDesk.DataAccess.Repositories.MenuTableRepositories;
using DineDesk.Entity.Entities;

namespace DineDesk.Business.Concrete;

public class MenuTableService(IMenuTableRepository _repository) : IMenuTableService
{
    public Task<BaseResult<object>> CreateAsync(MenuTable entity)
    {
        throw new NotImplementedException();
    }

    public Task<BaseResult<object>> DeleteAsync(MenuTable entity)
    {
        throw new NotImplementedException();
    }

    public Task<BaseResult<List<MenuTable>>> GetAllAsync()
    {
        throw new NotImplementedException();
    }

    public Task<BaseResult<MenuTable>> GetByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public async Task<int> GetMenuTableCount()
    {
        return await _repository.MenuTableCount();
    }

    public Task<BaseResult<object>> UpdateAsync(MenuTable entity)
    {
        throw new NotImplementedException();
    }
}
