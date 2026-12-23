using DineDesk.DataAccess.Concrete;
using DineDesk.DataAccess.Repositories.GenericRepositories;
using DineDesk.Entity.Entities;

namespace DineDesk.DataAccess.Repositories.CategoryRepositories;

public class CategoryRepository(DineDeskContext context) : GenericRepository<Category>(context), ICategoryRepository
{
}
