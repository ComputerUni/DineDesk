using DineDesk.DataAccess.Repositories.GenericRepositories;
using DineDesk.Entity.Entities;

namespace DineDesk.DataAccess.Repositories.MessageRepositories;

public interface IMessageRepository : IRepository<Message>
{
    Task<List<Message>> GetConversationHistoryAsync(int userId, int otherUserId);
    Task MarkAsReadAsync(int senderId, int receiverId);
}
