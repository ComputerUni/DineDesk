using DineDesk.DataAccess.Concrete;
using DineDesk.DataAccess.Repositories.GenericRepositories;
using DineDesk.Entity.Entities;
using Microsoft.EntityFrameworkCore;

namespace DineDesk.DataAccess.Repositories.MessageRepositories;

public class MessageRepository(DineDeskContext context) : GenericRepository<Message>(context), IMessageRepository
{
    public async Task<List<Message>> GetConversationHistoryAsync(int userId, int otherUserId)
    {
        return await context.Messages.AsNoTracking().Where(x => (x.SenderId == userId && x.ReceiverId == otherUserId) || (x.SenderId == otherUserId && x.ReceiverId == userId)).OrderBy(x => x.SendDate).ToListAsync();
    }

    public async Task MarkAsReadAsync(int senderId, int receiverId)
    {
        await context.Messages.Where(x => !x.IsRead && x.SenderId == senderId && x.ReceiverId == receiverId).ExecuteUpdateAsync(setters => setters.SetProperty(m => m.IsRead, true));
    }
}
