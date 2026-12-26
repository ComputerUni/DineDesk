using DineDesk.DataAccess.Concrete;
using DineDesk.DataAccess.Repositories.GenericRepositories;
using DineDesk.Entity.Entities;

namespace DineDesk.DataAccess.Repositories.OrderRepositories;

public class OrderRepository(DineDeskContext context) : GenericRepository<Order>(context), IOrderRepository
{
}
