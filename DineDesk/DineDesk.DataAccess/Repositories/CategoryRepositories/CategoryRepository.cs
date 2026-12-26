using DineDesk.DataAccess.Concrete;
using DineDesk.DataAccess.Repositories.GenericRepositories;
using DineDesk.Entity.Entities;
using Microsoft.EntityFrameworkCore;

namespace DineDesk.DataAccess.Repositories.CategoryRepositories;

public class CategoryRepository(DineDeskContext context) : GenericRepository<Category>(context), ICategoryRepository
{
    public async Task<int> CategoryCount()
    {
        return await context.Categories.CountAsync();
    }
}
