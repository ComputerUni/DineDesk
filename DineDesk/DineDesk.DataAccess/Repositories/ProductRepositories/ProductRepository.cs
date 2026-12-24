using DineDesk.DataAccess.Concrete;
using DineDesk.DataAccess.Repositories.GenericRepositories;
using DineDesk.Entity.Entities;
using Microsoft.EntityFrameworkCore;

namespace DineDesk.DataAccess.Repositories.ProductRepositories;

public class ProductRepository(DineDeskContext context) : GenericRepository<Product>(context), IProductRepository
{
    public async Task<List<Product>> GetProductsWithCategories()
    {
        return await context.Products.Include(x => x.Category).AsNoTracking().ToListAsync();
    }
}
