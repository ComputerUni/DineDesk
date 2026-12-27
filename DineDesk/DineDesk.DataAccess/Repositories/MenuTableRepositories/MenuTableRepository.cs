using DineDesk.DataAccess.Concrete;
using DineDesk.DataAccess.Repositories.GenericRepositories;
using DineDesk.Entity.Entities;
using Microsoft.EntityFrameworkCore;

namespace DineDesk.DataAccess.Repositories.MenuTableRepositories;

public class MenuTableRepository(DineDeskContext context) : GenericRepository<MenuTable>(context), IMenuTableRepository
{
    public async Task<int> MenuTableCount()
    {
        return await context.MenuTables.CountAsync();
    }
}
