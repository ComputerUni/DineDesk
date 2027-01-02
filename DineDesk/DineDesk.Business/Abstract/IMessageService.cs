using DineDesk.Business.Base;
using DineDesk.Entity.Entities;

namespace DineDesk.Business.Abstract;

public interface IMessageService : IGenericService<Message>
{
    Task<BaseResult<List<Message>>> GetConversationHistoryAsync(int userId, int otherUserId);
    Task<BaseResult<object>> MarkAsReadAsync(int senderId, int receiverId);
}
