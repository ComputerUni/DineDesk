using DineDesk.DataAccess.Concrete;
using DineDesk.DataAccess.Repositories.GenericRepositories;
using DineDesk.Entity.Entities;

namespace DineDesk.DataAccess.Repositories.DiscountRepositories;

public class DiscountRepository(DineDeskContext context) : GenericRepository<Discount>(context), IDiscountRepository 
{
}
