using DineDesk.DataAccess.Concrete;
using DineDesk.DataAccess.Repositories.GenericRepositories;
using DineDesk.Entity.Entities;

namespace DineDesk.DataAccess.Repositories.OrderDetailRepositories;

public class OrderDetailRepository(DineDeskContext context) : GenericRepository<OrderDetail>(context), IOrderDetailRepository
{
}
