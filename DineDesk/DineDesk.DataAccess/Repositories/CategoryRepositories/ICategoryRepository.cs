using DineDesk.DataAccess.Repositories.GenericRepositories;
using DineDesk.Entity.Entities;

namespace DineDesk.DataAccess.Repositories.CategoryRepositories;

public interface ICategoryRepository : IRepository<Category>
{
    Task<int> CategoryCount();
}
