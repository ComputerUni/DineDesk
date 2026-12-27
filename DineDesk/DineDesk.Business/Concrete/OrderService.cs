using DineDesk.Business.Abstract;
using DineDesk.Business.Base;
using DineDesk.DataAccess.Repositories.OrderRepositories;
using DineDesk.DataAccess.UnitOfWorks;
using DineDesk.Entity.Entities;

namespace DineDesk.Business.Concrete;

public class OrderService(IOrderRepository _repository, IUnitOfWork _unitOfWork) : IOrderService
{
    public async Task<BaseResult<object>> CreateAsync(Order entity)
    {
        await _repository.CreateAsync(entity);
        await _unitOfWork.SaveChangesAsync();
        return BaseResult<object>.Success(entity);
    }

    public async Task<BaseResult<object>> DeleteAsync(Order entity)
    {
        _repository.Delete(entity);
        await _unitOfWork.SaveChangesAsync();
        return BaseResult<object>.Success("Sipariş bilgisi başarıyla silindi.");
    }

    public async Task<int> GetActiveOrderCount()
    {
        return await _repository.ActiveOrderCount();
    }

    public async Task<BaseResult<List<Order>>> GetAllAsync()
    {
        var values = await _repository.GetAllAsync();
        return BaseResult<List<Order>>.Success(values);
    }

    public async Task<BaseResult<Order>> GetByIdAsync(int id)
    {
        var value = await _repository.GetByIdAsync(id);
        if(value is null)
        {
            return BaseResult<Order>.Fail("Bu ID'ye ait sipariş bilgisi bulunamadı.");
        }

        return BaseResult<Order>.Success(value);
    }

    public async Task<decimal> GetLastOrderPrice()
    {
        return await _repository.LastOrderPrice();
    }

    public async Task<decimal> GetTodayTotalPrice()
    {
        return await _repository.TodayTotalPrice();
    }

    public async Task<int> GetTotalOrderCount()
    {
        return await _repository.TotalOrderCount();
    }

    public async Task<BaseResult<object>> UpdateAsync(Order entity)
    {
        var order = await _repository.GetByIdAsync(entity.Id);
        if (order is null)
        {
            return BaseResult<object>.Fail("Bu ID'ye ait sipariş bilgisi bulunamadı.");
        }
        _repository.Update(entity);
        await _unitOfWork.SaveChangesAsync();
        return BaseResult<object>.Success("Sipariş bilgisi başarıyla güncellendi");
    }
}
