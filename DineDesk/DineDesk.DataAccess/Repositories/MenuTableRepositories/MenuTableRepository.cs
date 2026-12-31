using DineDesk.DataAccess.Concrete;
using DineDesk.DataAccess.Repositories.GenericRepositories;
using DineDesk.Entity.Entities;
using Microsoft.EntityFrameworkCore;

namespace DineDesk.DataAccess.Repositories.MenuTableRepositories;

public class MenuTableRepository(DineDeskContext context) : GenericRepository<MenuTable>(context), IMenuTableRepository
{
    public async Task<MenuTable?> GetMenuTableWithBasketsByIdAsync(int id)
    {
        return await context.MenuTables.Include(x => x.Baskets).ThenInclude(x => x.Product).FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<int> MenuTableCount()
    {
        return await context.MenuTables.CountAsync();
    }
}
