using DineDesk.Business.Abstract;
using DineDesk.Business.Base;
using DineDesk.DataAccess.Repositories.BookingRepositories;
using DineDesk.DataAccess.UnitOfWorks;
using DineDesk.Entity.Entities;

namespace DineDesk.Business.Concrete;

public class BookingService(IBookingRepository _repository, IUnitOfWork _unitOfWork) : IBookingService
{
    public async Task<BaseResult<object>> CreateAsync(Booking entity)
    {
        await _repository.CreateAsync(entity);
        await _unitOfWork.SaveChangesAsync();
        return BaseResult<object>.Success(entity);
    }

    public async Task<BaseResult<object>> DeleteAsync(Booking entity)
    {
        _repository.Update(entity);
        await _unitOfWork.SaveChangesAsync();
        return BaseResult<object>.Success("Rezervasyon bilgisi başarıyla silindi.");
    }

    public async Task<BaseResult<List<Booking>>> GetAllAsync()
    {
        var values = await _repository.GetAllAsync();
        return BaseResult<List<Booking>>.Success(values);
    }

    public async Task<BaseResult<Booking>> GetByIdAsync(int id)
    {
        var value = await _repository.GetByIdAsync(id);
        if (value is null)
        {
            return BaseResult<Booking>.Fail("Bu ID'ye ait rezervasyon bilgisi bulunamadı.");
        }
        return BaseResult<Booking>.Success(value);
    }

    public async Task<BaseResult<object>> UpdateAsync(Booking entity)
    {
        var booking = await _repository.GetByIdAsync(entity.Id);
        if (booking is null)
        {
            return BaseResult<object>.Fail("Bu ID'ye ait rezervasyon bilgisi bulunamadı.");
        }
        _repository.Update(entity);
        await _unitOfWork.SaveChangesAsync();
        return BaseResult<object>.Success("Rezervasyon bilgisi başarıyla güncellendi");
    }
}
