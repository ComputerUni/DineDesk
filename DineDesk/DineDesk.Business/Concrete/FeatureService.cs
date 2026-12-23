using DineDesk.Business.Abstract;
using DineDesk.Business.Base;
using DineDesk.DataAccess.Repositories.FeatureRepositories;
using DineDesk.DataAccess.UnitOfWorks;
using DineDesk.Entity.Entities;

namespace DineDesk.Business.Concrete;

public class FeatureService(IFeatureRepository _repository, IUnitOfWork _unitOfWork) : IFeatureService
{
    public async Task<BaseResult<object>> CreateAsync(Feature entity)
    {
        await _repository.CreateAsync(entity);
        await _unitOfWork.SaveChangesAsync();
        return BaseResult<object>.Success(entity);
    }

    public async Task<BaseResult<object>> DeleteAsync(Feature entity)
    {
        _repository.Update(entity);
        await _unitOfWork.SaveChangesAsync();
        return BaseResult<object>.Success("Özellik bilgisi başarıyla silindi.");
    }

    public async Task<BaseResult<List<Feature>>> GetAllAsync()
    {
        var values = await _repository.GetAllAsync();
        return BaseResult<List<Feature>>.Success(values);
    }

    public async Task<BaseResult<Feature>> GetByIdAsync(int id)
    {
        var value = await _repository.GetByIdAsync(id);
        if (value is null)
        {
            return BaseResult<Feature>.Fail("Bu ID'ye ait özellik bilgisi bulunamadı.");
        }
        return BaseResult<Feature>.Success(value);
    }

    public async Task<BaseResult<object>> UpdateAsync(Feature entity)
    {
        var feature = await _repository.GetByIdAsync(entity.Id);
        if (feature is null)
        {
            return BaseResult<object>.Fail("Bu ID'ye ait özellik bilgisi bulunamadı.");
        }
        _repository.Update(entity);
        await _unitOfWork.SaveChangesAsync();
        return BaseResult<object>.Success("Özellik bilgisi başarıyla güncellendi");
    }
}
