using DineDesk.Business.Base;
using DineDesk.Entity.Entities;

namespace DineDesk.Business.Abstract;

public interface IProductService : IGenericService<Product>
{
    Task<BaseResult<List<Product>>> GetProductsWithCategories();
    Task<int> GetProductCountAsync();
    Task<int> GetProductCountByCategoryNameHamburger();
    Task<int> GetProductCountByCategoryNamePizza();
    Task<decimal> GetAverageProductPrice();
    Task<string> GetProductNameByMaxPrice();
    Task<string> GetProductNameByMinPrice();
    Task<decimal> GetAverageHamburgerPrice();
}
