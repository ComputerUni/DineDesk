using DineDesk.Business.Abstract;
using DineDesk.Business.Base;
using DineDesk.DataAccess.Repositories.ContactRepositories;
using DineDesk.DataAccess.UnitOfWorks;
using DineDesk.Entity.Entities;

namespace DineDesk.Business.Concrete;

public class ContactService(IContactRepository _repository, IUnitOfWork _unitOfWork) : IContactService
{
    public async Task<BaseResult<object>> CreateAsync(Contact entity)
    {
        await _repository.CreateAsync(entity);
        await _unitOfWork.SaveChangesAsync();
        return BaseResult<object>.Success(entity);
    }

    public async Task<BaseResult<object>> DeleteAsync(Contact entity)
    {
        _repository.Delete(entity);
        await _unitOfWork.SaveChangesAsync();
        return BaseResult<object>.Success("İletişim bilgisi başarıyla silindi.");
    }

    public async Task<BaseResult<List<Contact>>> GetAllAsync()
    {
        var values = await _repository.GetAllAsync();
        return BaseResult<List<Contact>>.Success(values);
    }

    public async Task<BaseResult<Contact>> GetByIdAsync(int id)
    {
        var value = await _repository.GetByIdAsync(id);
        if (value is null)
        {
            return BaseResult<Contact>.Fail("Bu ID'ye ait iletişim bilgisi bulunamadı.");
        }
        return BaseResult<Contact>.Success(value);
    }

    public async Task<BaseResult<object>> UpdateAsync(Contact entity)
    {
        var contact = await _repository.GetByIdAsync(entity.Id);
        if (contact is null)
        {
            return BaseResult<object>.Fail("Bu ID'ye ait iletişim bilgisi bulunamadı.");
        }
        _repository.Update(entity);
        await _unitOfWork.SaveChangesAsync();
        return BaseResult<object>.Success("İletişim bilgisi başarıyla güncellendi");
    }
}
