using DineDesk.DataAccess.Concrete;
using DineDesk.DataAccess.Repositories.GenericRepositories;
using DineDesk.Entity.Entities;
using Microsoft.EntityFrameworkCore;

namespace DineDesk.DataAccess.Repositories.OrderRepositories;

public class OrderRepository(DineDeskContext context) : GenericRepository<Order>(context), IOrderRepository
{
    public async Task<int> ActiveOrderCount()
    {
        return await context.Orders.Where(x => x.Description == "Müşteri Masada").CountAsync();
    }

    public async Task<decimal> LastOrderPrice()
    {
        return await context.Orders.OrderByDescending(x => x.Id).Take(1).Select(x => x.TotalPrice).FirstOrDefaultAsync();
    }

    public async Task<int> TotalOrderCount()
    {
        return await context.Orders.CountAsync();
    }
}
