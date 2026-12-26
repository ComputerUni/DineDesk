using DineDesk.Business.Abstract;
using DineDesk.Business.Base;
using DineDesk.DataAccess.Repositories.OrderDetailRepositories;
using DineDesk.DataAccess.UnitOfWorks;
using DineDesk.Entity.Entities;

namespace DineDesk.Business.Concrete;

public class OrderDetailService(IOrderDetailRepository _repository, IUnitOfWork _unitOfWork) : IOrderDetailService
{
    public async Task<BaseResult<object>> CreateAsync(OrderDetail entity)
    {
        await _repository.CreateAsync(entity);
        await _unitOfWork.SaveChangesAsync();
        return BaseResult<object>.Success(entity);
    }

    public async Task<BaseResult<object>> DeleteAsync(OrderDetail entity)
    {
        _repository.Delete(entity);
        await _unitOfWork.SaveChangesAsync();
        return BaseResult<object>.Success("Sipariş detay bilgisi başarıyla silindi");
    }

    public async Task<BaseResult<List<OrderDetail>>> GetAllAsync()
    {
        var values = await _repository.GetAllAsync();
        return BaseResult<List<OrderDetail>>.Success(values);
    }

    public async Task<BaseResult<OrderDetail>> GetByIdAsync(int id)
    {
        var value = await _repository.GetByIdAsync(id);
        if(value is null)
        {
            return BaseResult<OrderDetail>.Fail("Bu ID'ye ait sipariş detay bilgisi bulunamadı");
        }
        return BaseResult<OrderDetail>.Success(value);
    }

    public async Task<List<OrderDetail>> GetOrderDetailsByOrderIdAsync(int id)
    {
        return await _repository.GetOrderDetailsByOrderIdAsync(id);
    }

    public async Task<BaseResult<object>> UpdateAsync(OrderDetail entity)
    {
        var orderDetail = await _repository.GetByIdAsync(entity.Id);
        if (orderDetail is null)
        {
            return BaseResult<object>.Fail("Bu ID'ye ait sipariş detay bilgisi bulunamadı.");
        }
        _repository.Update(entity);
        await _unitOfWork.SaveChangesAsync();
        return BaseResult<object>.Success("Sipariş detay bilgisi başarıyla güncellendi");
    }
}
