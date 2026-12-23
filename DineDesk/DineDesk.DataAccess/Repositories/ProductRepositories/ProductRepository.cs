using DineDesk.DataAccess.Concrete;
using DineDesk.DataAccess.Repositories.GenericRepositories;
using DineDesk.Entity.Entities;

namespace DineDesk.DataAccess.Repositories.ProductRepositories;

public class ProductRepository(DineDeskContext context) : GenericRepository<Product>(context), IProductRepository
{
}
