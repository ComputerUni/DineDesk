using DineDesk.DataAccess.Concrete;
using DineDesk.DataAccess.Repositories.GenericRepositories;
using DineDesk.Entity.Entities;
using Microsoft.EntityFrameworkCore;

namespace DineDesk.DataAccess.Repositories.NotificationRepositories;

public class NotificationRepository(DineDeskContext context) : GenericRepository<Notification>(context), INotificationRepository
{
    public async Task<List<Notification>> GetAllNotificationByFalse()
    {
        return await context.Notifications.Where(x => x.Status == false).ToListAsync();
    }

    public async Task<int> NotificationCountByStatusFalse()
    {
        return await context.Notifications.Where(x => x.Status == false).CountAsync();
    }

    public async Task NotificationStatusChangeToFalse(int id)
    {
        var value = await context.Notifications.FindAsync(id);
        value.Status = false;
    }

    public async Task NotificationStatusChangeToTrue(int id)
    {
        var value = await context.Notifications.FindAsync(id);
        value.Status = true;
    }
}
