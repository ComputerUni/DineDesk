using DineDesk.DataAccess.Concrete;
using DineDesk.DataAccess.Repositories.GenericRepositories;
using DineDesk.Entity.Entities;
using Microsoft.EntityFrameworkCore;

namespace DineDesk.DataAccess.Repositories.ProductRepositories;

public class ProductRepository(DineDeskContext context) : GenericRepository<Product>(context), IProductRepository
{
    public async Task<decimal> AverageProductPrice()
    {
        return await context.Products.AverageAsync(x => x.Price);
    }

    public async Task<decimal> AverageHamburgerPrice()
    {
        return await context.Products.Include(x => x.Category).Where(x => x.Category.Name == "Hamburger").AverageAsync(x => x.Price);
    }

    public async Task<List<Product>> GetProductsWithCategories()
    {
        return await context.Products.Include(x => x.Category).AsNoTracking().ToListAsync();
    }

    public async Task<int> ProductCount()
    {
        return await context.Products.CountAsync();
    }

    public async Task<int> ProductCountByCategoryNameHamburger()
    {
        return await context.Products.CountAsync(x => x.Category.Name == "Hamburger");
    }

    public async Task<int> ProductCountByCategoryNamePizza()
    {
        return await context.Products.CountAsync(x => x.Category.Name == "Pizza");
    }

    public async Task<string> ProductNameByMaxPrice()
    {
        return await context.Products.OrderByDescending(x => x.Price).Select(x => x.Name).FirstOrDefaultAsync();
    }

    public async Task<string> ProductNameByMinPrice()
    {
        return await context.Products.OrderBy(x => x.Price).Select(x => x.Name).FirstOrDefaultAsync();
    }
}
