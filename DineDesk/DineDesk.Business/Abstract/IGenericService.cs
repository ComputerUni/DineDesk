using DineDesk.Business.Base;

namespace DineDesk.Business.Abstract;

public interface IGenericService<T> where T : class
{
    Task<BaseResult<List<T>>> GetAllAsync();
    Task<BaseResult<T>> GetByIdAsync(int id);
    Task<BaseResult<object>> CreateAsync(T entity);
    Task<BaseResult<object>> UpdateAsync(T entity);
    Task<BaseResult<object>> DeleteAsync(T entity);
}
