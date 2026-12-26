using DineDesk.Entity.Entities;

namespace DineDesk.Business.Abstract;

public interface IExpenseService : IGenericService<Expense>
{
    Task<decimal> GetTotalExpenseAmount();
    Task<decimal> GetTodayExpenseAmount();
    Task<decimal> GetAverageExpenseAmount();
    Task<decimal> GetLastExpenseAmount();
}
