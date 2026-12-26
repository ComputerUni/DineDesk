using DineDesk.DataAccess.Repositories.GenericRepositories;
using DineDesk.Entity.Entities;

namespace DineDesk.DataAccess.Repositories.ExpenseRepositories;

public interface IExpenseRepository : IRepository<Expense>
{
    Task<decimal> GetTotalExpenseAmount();
    Task<decimal> GetTodayExpenseAmount();
    Task<decimal> GetAverageExpenseAmount();
    Task<decimal> GetLastExpenseAmount();
}
