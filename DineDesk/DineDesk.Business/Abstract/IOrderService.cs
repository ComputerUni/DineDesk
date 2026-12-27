using DineDesk.Entity.Entities;

namespace DineDesk.Business.Abstract;

public interface IOrderService : IGenericService<Order>
{
    Task<int> GetTotalOrderCount();
    Task<int> GetActiveOrderCount();
    Task<decimal> GetLastOrderPrice();
    Task<decimal> GetTodayTotalPrice();
}
