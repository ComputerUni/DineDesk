using DineDesk.Entity.Entities;

namespace DineDesk.Business.Abstract;

public interface ICategoryService : IGenericService<Category>
{
    Task<int> GetCategoryCountAsync();
    Task<int> GetActiveCategoryCount();
    Task<int> GetPassiveCategoryCount();
}
