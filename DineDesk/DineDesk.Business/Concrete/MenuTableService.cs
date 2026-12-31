using DineDesk.Business.Abstract;
using DineDesk.Business.Base;
using DineDesk.DataAccess.Repositories.MenuTableRepositories;
using DineDesk.DataAccess.UnitOfWorks;
using DineDesk.Entity.Entities;

namespace DineDesk.Business.Concrete;

public class MenuTableService(IMenuTableRepository _repository, IUnitOfWork _unitOfWork) : IMenuTableService
{
    public async Task<BaseResult<object>> CreateAsync(MenuTable entity)
    {
        await _repository.CreateAsync(entity);
        await _unitOfWork.SaveChangesAsync();
        return BaseResult<object>.Success(entity);
    }

    public async Task<BaseResult<object>> DeleteAsync(MenuTable entity)
    {
        _repository.Delete(entity);
        await _unitOfWork.SaveChangesAsync();
        return BaseResult<object>.Success("Masa bilgisi başarıyla silindi.");
    }

    public async Task<BaseResult<List<MenuTable>>> GetAllAsync()
    {
        var values = await _repository.GetAllAsync();
        return BaseResult<List<MenuTable>>.Success(values);
    }

    public async Task<BaseResult<MenuTable>> GetByIdAsync(int id)
    {
        var value = await _repository.GetByIdAsync(id);
        if (value is null)
        {
            return BaseResult<MenuTable>.Fail("Bu ID'ye ait masa bilgisi bulunamadı.");
        }
        return BaseResult<MenuTable>.Success(value);
    }

    public async Task<int> GetMenuTableCount()
    {
        return await _repository.MenuTableCount();
    }

    public async Task<BaseResult<MenuTable?>> GetMenuTableWithBasketsByIdAsync(int id)
    {
        var value = await _repository.GetMenuTableWithBasketsByIdAsync(id);
        if (value is null)
        {
            return BaseResult<MenuTable?>.Fail("Bu ID'ye ait masa bilgisi bulunamadı.");
        }
        return BaseResult<MenuTable?>.Success(value);
    }

    public async Task<BaseResult<object>> UpdateAsync(MenuTable entity)
    {
        var menuTable = await _repository.GetByIdAsync(entity.Id);
        if (menuTable is null)
        {
            return BaseResult<object>.Fail("Bu ID'ye ait masa bilgisi bulunamadı.");
        }
        _repository.Update(entity);
        await _unitOfWork.SaveChangesAsync();
        return BaseResult<object>.Success("Masa bilgisi başarıyla güncellendi");
    }
}
