using DineDesk.Business.Abstract;
using DineDesk.Business.Base;
using DineDesk.DataAccess.Repositories.CategoryRepositories;
using DineDesk.DataAccess.UnitOfWorks;
using DineDesk.Entity.Entities;

namespace DineDesk.Business.Concrete;

public class CategoryService(ICategoryRepository _repository, IUnitOfWork _unitOfWork) : ICategoryService
{
    public async Task<BaseResult<object>> CreateAsync(Category entity)
    {
        await _repository.CreateAsync(entity);
        await _unitOfWork.SaveChangesAsync();
        return BaseResult<object>.Success(entity);
    }

    public async Task<BaseResult<object>> DeleteAsync(Category entity)
    {
        _repository.Delete(entity);
        await _unitOfWork.SaveChangesAsync();
        return BaseResult<object>.Success("Kategori bilgisi başarıyla silindi.");
    }

    public async Task<int> GetActiveCategoryCount()
    {
        return await _repository.ActiveCategoryCount();
    }

    public async Task<BaseResult<List<Category>>> GetAllAsync()
    {
        var values = await _repository.GetAllAsync();
        return BaseResult<List<Category>>.Success(values);
    }

    public async Task<BaseResult<Category>> GetByIdAsync(int id)
    {
        var value = await _repository.GetByIdAsync(id);
        if (value is null)
        {
            return BaseResult<Category>.Fail("Bu ID'ye ait kategori bilgisi bulunamadı.");
        }
        return BaseResult<Category>.Success(value);
    }

    public async Task<int> GetCategoryCountAsync()
    {
        return await _repository.CategoryCount();
    }

    public async Task<int> GetPassiveCategoryCount()
    {
        return await _repository.PassiveCategoryCount();
    }

    public async Task<BaseResult<object>> UpdateAsync(Category entity)
    {
        var category = await _repository.GetByIdAsync(entity.Id);
        if (category is null)
        {
            return BaseResult<object>.Fail("Bu ID'ye ait kategori bilgisi bulunamadı.");
        }
        _repository.Update(entity);
        await _unitOfWork.SaveChangesAsync();
        return BaseResult<object>.Success("Kategori bilgisi başarıyla güncellendi");
    }
}
