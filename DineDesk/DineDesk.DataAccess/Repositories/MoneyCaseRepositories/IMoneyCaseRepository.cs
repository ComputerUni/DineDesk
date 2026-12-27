using DineDesk.DataAccess.Repositories.GenericRepositories;
using DineDesk.Entity.Entities;

namespace DineDesk.DataAccess.Repositories.MoneyCaseRepositories;

public interface IMoneyCaseRepository : IRepository<MoneyCase>
{
    Task<decimal> TotalMoneyCaseAmount();
}
