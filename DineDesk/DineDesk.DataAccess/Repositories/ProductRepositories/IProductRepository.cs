using DineDesk.DataAccess.Repositories.GenericRepositories;
using DineDesk.Entity.Entities;

namespace DineDesk.DataAccess.Repositories.ProductRepositories;

public interface IProductRepository : IRepository<Product>
{
    Task<List<Product>> GetProductsWithCategories();
}
