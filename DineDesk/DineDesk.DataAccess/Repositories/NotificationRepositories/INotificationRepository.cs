using DineDesk.DataAccess.Repositories.GenericRepositories;
using DineDesk.Entity.Entities;

namespace DineDesk.DataAccess.Repositories.NotificationRepositories;

public interface INotificationRepository : IRepository<Notification>
{
    Task<int> NotificationCountByStatusFalse();
    Task<List<Notification>> GetAllNotificationByFalse();
}
