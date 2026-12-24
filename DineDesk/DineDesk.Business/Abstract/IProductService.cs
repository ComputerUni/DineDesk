using DineDesk.Business.Base;
using DineDesk.Entity.Entities;

namespace DineDesk.Business.Abstract;

public interface IProductService : IGenericService<Product>
{
    Task<BaseResult<List<Product>>> GetProductsWithCategories();
}
