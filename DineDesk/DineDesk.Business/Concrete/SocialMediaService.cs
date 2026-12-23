using DineDesk.Business.Abstract;
using DineDesk.Business.Base;
using DineDesk.DataAccess.Repositories.SocialMediaRepositories;
using DineDesk.DataAccess.UnitOfWorks;
using DineDesk.Entity.Entities;

namespace DineDesk.Business.Concrete;

public class SocialMediaService(ISocialMediaRepository _repository, IUnitOfWork _unitOfWork) : ISocialMediaService
{
    public async Task<BaseResult<object>> CreateAsync(SocialMedia entity)
    {
        await _repository.CreateAsync(entity);
        await _unitOfWork.SaveChangesAsync();
        return BaseResult<object>.Success(entity);
    }

    public async Task<BaseResult<object>> DeleteAsync(SocialMedia entity)
    {
        _repository.Delete(entity);
        await _unitOfWork.SaveChangesAsync();
        return BaseResult<object>.Success("Sosyal medya bilgisi başarıyla silindi.");
    }

    public async Task<BaseResult<List<SocialMedia>>> GetAllAsync()
    {
        var values = await _repository.GetAllAsync();
        return BaseResult<List<SocialMedia>>.Success(values);
    }

    public async Task<BaseResult<SocialMedia>> GetByIdAsync(int id)
    {
        var value = await _repository.GetByIdAsync(id);
        if (value is null)
        {
            return BaseResult<SocialMedia>.Fail("Bu ID'ye ait sosyal medya bilgisi bulunamadı.");
        }
        return BaseResult<SocialMedia>.Success(value);
    }

    public async Task<BaseResult<object>> UpdateAsync(SocialMedia entity)
    {
        var social = await _repository.GetByIdAsync(entity.Id);
        if (social is null)
        {
            return BaseResult<object>.Fail("Bu ID'ye ait sosyal medya bilgisi bulunamadı.");
        }
        _repository.Update(entity);
        await _unitOfWork.SaveChangesAsync();
        return BaseResult<object>.Success("Sosyal medya bilgisi başarıyla güncellendi");
    }
}
