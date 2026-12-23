using DineDesk.Business.Abstract;
using DineDesk.Business.Base;
using DineDesk.DataAccess.Repositories.TestimonialRepositories;
using DineDesk.DataAccess.UnitOfWorks;
using DineDesk.Entity.Entities;

namespace DineDesk.Business.Concrete;

public class TestimonialService(ITestimonialRepository _repository, IUnitOfWork _unitOfWork) : ITestimonialService
{
    public async Task<BaseResult<object>> CreateAsync(Testimonial entity)
    {
        await _repository.CreateAsync(entity);
        await _unitOfWork.SaveChangesAsync();
        return BaseResult<object>.Success(entity);
    }

    public async Task<BaseResult<object>> DeleteAsync(Testimonial entity)
    {
        _repository.Update(entity);
        await _unitOfWork.SaveChangesAsync();
        return BaseResult<object>.Success("Hizmet bilgisi başarıyla silindi.");
    }

    public async Task<BaseResult<List<Testimonial>>> GetAllAsync()
    {
        var values = await _repository.GetAllAsync();
        return BaseResult<List<Testimonial>>.Success(values);
    }

    public async Task<BaseResult<Testimonial>> GetByIdAsync(int id)
    {
        var value = await _repository.GetByIdAsync(id);
        if (value is null)
        {
            return BaseResult<Testimonial>.Fail("Bu ID'ye ait hizmet bilgisi bulunamadı.");
        }
        return BaseResult<Testimonial>.Success(value);
    }

    public async Task<BaseResult<object>> UpdateAsync(Testimonial entity)
    {
        var testimonial = await _repository.GetByIdAsync(entity.Id);
        if (testimonial is null)
        {
            return BaseResult<object>.Fail("Bu ID'ye ait hizmet bilgisi bulunamadı.");
        }
        _repository.Update(entity);
        await _unitOfWork.SaveChangesAsync();
        return BaseResult<object>.Success("Hizmet bilgisi başarıyla güncellendi");
    }
}
