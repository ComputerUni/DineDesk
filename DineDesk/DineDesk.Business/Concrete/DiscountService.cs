using DineDesk.Business.Abstract;
using DineDesk.Business.Base;
using DineDesk.DataAccess.Repositories.DiscountRepositories;
using DineDesk.DataAccess.UnitOfWorks;
using DineDesk.Entity.Entities;

namespace DineDesk.Business.Concrete;

public class DiscountService(IDiscountRepository _repository, IUnitOfWork _unitOfWork) : IDiscountService
{
    public async Task<BaseResult<object>> CreateAsync(Discount entity)
    {
        await _repository.CreateAsync(entity);
        await _unitOfWork.SaveChangesAsync();
        return BaseResult<object>.Success(entity);
    }

    public async Task<BaseResult<object>> DeleteAsync(Discount entity)
    {
        _repository.Delete(entity);
        await _unitOfWork.SaveChangesAsync();
        return BaseResult<object>.Success("Kampanya bilgisi başarıyla silindi.");
    }

    public async Task<BaseResult<List<Discount>>> GetAllAsync()
    {
        var values = await _repository.GetAllAsync();
        return BaseResult<List<Discount>>.Success(values);
    }

    public async Task<BaseResult<Discount>> GetByIdAsync(int id)
    {
        var value = await _repository.GetByIdAsync(id);
        if (value is null)
        {
            return BaseResult<Discount>.Fail("Bu ID'ye ait kampanya bilgisi bulunamadı.");
        }
        return BaseResult<Discount>.Success(value);
    }

    public async Task<BaseResult<object>> UpdateAsync(Discount entity)
    {
        var discount = await _repository.GetByIdAsync(entity.Id);
        if (discount is null)
        {
            return BaseResult<object>.Fail("Bu ID'ye ait kampanya bilgisi bulunamadı.");
        }
        _repository.Update(entity);
        await _unitOfWork.SaveChangesAsync();
        return BaseResult<object>.Success("Kampanya bilgisi başarıyla güncellendi");
    }
}
