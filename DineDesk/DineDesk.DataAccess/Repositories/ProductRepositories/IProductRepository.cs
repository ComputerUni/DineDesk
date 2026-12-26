using DineDesk.DataAccess.Repositories.GenericRepositories;
using DineDesk.Entity.Entities;

namespace DineDesk.DataAccess.Repositories.ProductRepositories;

public interface IProductRepository : IRepository<Product>
{
    Task<List<Product>> GetProductsWithCategories();
    Task<int> ProductCount();
    Task<int> ProductCountByCategoryNameHamburger();
    Task<int> ProductCountByCategoryNamePizza();
    Task<decimal> AverageProductPrice();
    Task<string> ProductNameByMaxPrice();
    Task<string> ProductNameByMinPrice();
    Task<decimal> AverageHamburgerPrice();
}
