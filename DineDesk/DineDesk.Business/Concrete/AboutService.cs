using DineDesk.Business.Abstract;
using DineDesk.Business.Base;
using DineDesk.DataAccess.Repositories.AboutRepositories;
using DineDesk.DataAccess.UnitOfWorks;
using DineDesk.Entity.Entities;

namespace DineDesk.Business.Concrete;

public class AboutService(IAboutRepository _repository, IUnitOfWork _unitOfWork) : IAboutService
{
    public async Task<BaseResult<object>> CreateAsync(About entity)
    {
        await _repository.CreateAsync(entity);
        await _unitOfWork.SaveChangesAsync();
        return BaseResult<object>.Success(entity);
    }

    public async Task<BaseResult<object>> DeleteAsync(About entity)
    {
        _repository.Update(entity);
        await _unitOfWork.SaveChangesAsync();
        return BaseResult<object>.Success("Hakkımda bilgisi başarıyla silindi.");
    }

    public async Task<BaseResult<List<About>>> GetAllAsync()
    {
        var values = await _repository.GetAllAsync();
        return BaseResult<List<About>>.Success(values);
    }

    public async Task<BaseResult<About>> GetByIdAsync(int id)
    {
        var value = await _repository.GetByIdAsync(id);
        if(value is null)
        {
            return BaseResult<About>.Fail("Bu ID'ye ait hakkımda bilgisi bulunamadı.");
        }
        return BaseResult<About>.Success(value);
    }

    public async Task<BaseResult<object>> UpdateAsync(About entity)
    {
        var about = await _repository.GetByIdAsync(entity.Id);
        if(about is null)
        {
            return BaseResult<object>.Fail("Bu ID'ye ait hakkımda bilgisi bulunamadı.");
        }
        _repository.Update(entity);
        await _unitOfWork.SaveChangesAsync();
        return BaseResult<object>.Success("Hakkımda bilgisi başarıyla güncellendi");
    }
}
