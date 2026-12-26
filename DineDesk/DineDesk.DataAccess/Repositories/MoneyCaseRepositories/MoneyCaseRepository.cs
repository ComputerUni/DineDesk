using DineDesk.DataAccess.Concrete;
using DineDesk.DataAccess.Repositories.GenericRepositories;
using DineDesk.Entity.Entities;

namespace DineDesk.DataAccess.Repositories.MoneyCaseRepositories;

public class MoneyCaseRepository(DineDeskContext context) : GenericRepository<MoneyCase>(context), IMoneyCaseRepository
{
}
