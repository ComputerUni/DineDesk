using DineDesk.DataAccess.Concrete;
using DineDesk.DataAccess.Repositories.GenericRepositories;
using DineDesk.Entity.Entities;
using Microsoft.EntityFrameworkCore;

namespace DineDesk.DataAccess.Repositories.OrderDetailRepositories;

public class OrderDetailRepository(DineDeskContext context) : GenericRepository<OrderDetail>(context), IOrderDetailRepository
{
    public async Task<List<OrderDetail>> GetOrderDetailsByOrderIdAsync(int id)
    {
        return await context.OrderDetails.Include(x => x.Product).Where(x => x.OrderId == id).ToListAsync();
    }
}
