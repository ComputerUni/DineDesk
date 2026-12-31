using DineDesk.Business.Base;
using DineDesk.Entity.Entities;

namespace DineDesk.Business.Abstract;

public interface INotificationService : IGenericService<Notification>
{
    Task<int> NotificationCountByStatusFalse();
    Task<BaseResult<List<Notification>>> GetAllNotificationByFalse();
    Task<BaseResult<object>> NotificationStatusChangeToFalse(int id);
    Task<BaseResult<object>> NotificationStatusChangeToTrue(int id);
}
