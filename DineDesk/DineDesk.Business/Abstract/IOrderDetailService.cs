using DineDesk.Entity.Entities;

namespace DineDesk.Business.Abstract;

public interface IOrderDetailService : IGenericService<OrderDetail>
{
    Task<List<OrderDetail>> GetOrderDetailsByOrderIdAsync(int id);
}
