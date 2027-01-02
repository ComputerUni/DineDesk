using DineDesk.Business.Abstract;
using DineDesk.Business.Base;
using DineDesk.DataAccess.Repositories.MessageRepositories;
using DineDesk.DataAccess.UnitOfWorks;
using DineDesk.Entity.Entities;

namespace DineDesk.Business.Concrete;

public class MessageService(IMessageRepository _repository, IUnitOfWork _unitOfWork) : IMessageService
{
    public async Task<BaseResult<object>> CreateAsync(Message entity)
    {
        await _repository.CreateAsync(entity);
        await _unitOfWork.SaveChangesAsync();
        return BaseResult<object>.Success(entity);
    }

    public async Task<BaseResult<object>> DeleteAsync(Message entity)
    {
        _repository.Delete(entity);
        await _unitOfWork.SaveChangesAsync();
        return BaseResult<object>.Success("Mesaj bilgisi başarıyla silindi.");
    }

    public async Task<BaseResult<List<Message>>> GetAllAsync()
    {
        var values = await _repository.GetAllAsync();
        return BaseResult<List<Message>>.Success(values);
    }

    public async Task<BaseResult<Message>> GetByIdAsync(int id)
    {
        var value = await _repository.GetByIdAsync(id);
        if (value is null)
        {
            return BaseResult<Message>.Fail("Bu ID'ye ait mesaj bilgisi bulunamadı.");
        }
        return BaseResult<Message>.Success(value);
    }

    public async Task<BaseResult<List<Message>>> GetConversationHistoryAsync(int userId, int otherUserId)
    {
        await MarkAsReadAsync(otherUserId, userId);
        var result = await _repository.GetConversationHistoryAsync(userId, otherUserId);
        return BaseResult<List<Message>>.Success(result);
    }

    public async Task<BaseResult<object>> MarkAsReadAsync(int senderId, int receiverId)
    {
        await _repository.MarkAsReadAsync(senderId, receiverId);
        return BaseResult<object>.Success();
    }

    public async Task<BaseResult<object>> UpdateAsync(Message entity)
    {
        var message = await _repository.GetByIdAsync(entity.Id);
        if (message is null)
        {
            return BaseResult<object>.Fail("Bu ID'ye ait mesaj bilgisi bulunamadı.");
        }
        _repository.Update(entity);
        await _unitOfWork.SaveChangesAsync();
        return BaseResult<object>.Success("Mesaj bilgisi başarıyla güncellendi");
    }
}
