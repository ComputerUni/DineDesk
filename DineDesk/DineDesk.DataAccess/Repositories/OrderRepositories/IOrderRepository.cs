using DineDesk.DataAccess.Repositories.GenericRepositories;
using DineDesk.Entity.Entities;

namespace DineDesk.DataAccess.Repositories.OrderRepositories;

public interface IOrderRepository : IRepository<Order>
{
    Task<int> TotalOrderCount();
    Task<int> ActiveOrderCount();
    Task<decimal> LastOrderPrice();
    Task<decimal> TodayTotalPrice();
}
