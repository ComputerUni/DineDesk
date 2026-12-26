using DineDesk.DataAccess.Repositories.GenericRepositories;
using DineDesk.Entity.Entities;

namespace DineDesk.DataAccess.Repositories.OrderDetailRepositories;

public interface IOrderDetailRepository : IRepository<OrderDetail>
{
    Task<List<OrderDetail>> GetOrderDetailsByOrderIdAsync(int id);
}
