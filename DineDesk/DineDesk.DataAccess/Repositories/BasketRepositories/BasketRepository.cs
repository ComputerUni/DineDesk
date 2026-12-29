using DineDesk.DataAccess.Concrete;
using DineDesk.DataAccess.Repositories.GenericRepositories;
using DineDesk.Entity.Entities;
using Microsoft.EntityFrameworkCore;

namespace DineDesk.DataAccess.Repositories.BasketRepositories;

public class BasketRepository(DineDeskContext context) : GenericRepository<Basket>(context), IBasketRepository
{
    public async Task<List<Basket>> GetBasketByMenuTableNumberAsync(int id)
    {
        return await context.Baskets.Include(x => x.Product).Where(x => x.MenuTableId == id).ToListAsync();
    }

    public async Task<Basket?> GetBasketByTableAndProductAsync(int menuTableId, int productId)
    {
        return await context.Baskets.FirstOrDefaultAsync(x => x.MenuTableId == menuTableId && x.ProductId == productId);
    }
}
