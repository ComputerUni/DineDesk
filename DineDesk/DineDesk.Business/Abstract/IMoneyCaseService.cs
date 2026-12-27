using DineDesk.Entity.Entities;

namespace DineDesk.Business.Abstract;

public interface IMoneyCaseService : IGenericService<MoneyCase>
{
    Task<decimal> GetTotalMoneyCaseAmount();
}
