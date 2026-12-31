using DineDesk.Business.Abstract;
using DineDesk.Business.Base;
using DineDesk.DataAccess.Repositories.NotificationRepositories;
using DineDesk.DataAccess.UnitOfWorks;
using DineDesk.Entity.Entities;

namespace DineDesk.Business.Concrete;

public class NotificationService(INotificationRepository _repository, IUnitOfWork _unitOfWork) : INotificationService
{
    public async Task<BaseResult<object>> CreateAsync(Notification entity)
    {
        await _repository.CreateAsync(entity);
        await _unitOfWork.SaveChangesAsync();
        return BaseResult<object>.Success(entity);
    }

    public async Task<BaseResult<object>> DeleteAsync(Notification entity)
    {
        _repository.Delete(entity);
        await _unitOfWork.SaveChangesAsync();
        return BaseResult<object>.Success();
    }

    public async Task<BaseResult<List<Notification>>> GetAllAsync()
    {
        var values = await _repository.GetAllAsync();
        return BaseResult<List<Notification>>.Success(values);
    }

    public async Task<BaseResult<List<Notification>>> GetAllNotificationByFalse()
    {
        var values = await _repository.GetAllNotificationByFalse();
        return BaseResult<List<Notification>>.Success(values);
    }

    public async Task<BaseResult<Notification>> GetByIdAsync(int id)
    {
        var value = await _repository.GetByIdAsync(id);
        if (value is null)
        {
            return BaseResult<Notification>.Fail("Bu ID'ye ait bildirim bilgisi bulunamadı.");
        }
        return BaseResult<Notification>.Success(value);
    }

    public async Task<int> NotificationCountByStatusFalse()
    {
        return await _repository.NotificationCountByStatusFalse();
    }

    public async Task<BaseResult<object>> NotificationStatusChangeToFalse(int id)
    {
        await _repository.NotificationStatusChangeToFalse(id);
        var result = await _unitOfWork.SaveChangesAsync();
        return BaseResult<object>.Success("Bildirim okunmadı olarak işaretlendi");
    }

    public async Task<BaseResult<object>> NotificationStatusChangeToTrue(int id)
    {
        await _repository.NotificationStatusChangeToTrue(id);
        var result = await _unitOfWork.SaveChangesAsync();
        return BaseResult<object>.Success("Bildirim okundu olarak işaretlendi");
    }

    public async Task<BaseResult<object>> UpdateAsync(Notification entity)
    {
        var notification = await _repository.GetByIdAsync(entity.Id);
        if(notification is null)
        {
            return BaseResult<object>.Fail("Bu ID'ye ait bildirim bilgisi bulunamadı.");
        }
        _repository.Update(entity);
        await _unitOfWork.SaveChangesAsync();
        return BaseResult<object>.Success("Bildirim bilgisi başarıyla güncellendi.");
    }
}
