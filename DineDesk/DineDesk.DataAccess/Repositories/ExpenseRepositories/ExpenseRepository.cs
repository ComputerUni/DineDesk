using DineDesk.DataAccess.Concrete;
using DineDesk.DataAccess.Repositories.GenericRepositories;
using DineDesk.Entity.Entities;
using Microsoft.EntityFrameworkCore;

namespace DineDesk.DataAccess.Repositories.ExpenseRepositories;

public class ExpenseRepository(DineDeskContext context) : GenericRepository<Expense>(context), IExpenseRepository
{
    public async Task<decimal> GetAverageExpenseAmount()
    {
        return await context.Expenses.AverageAsync(x => x.Amount);
    }

    public async Task<decimal> GetLastExpenseAmount()
    {
        return await context.Expenses.OrderByDescending(x => x.Id).Take(1).Select(x => x.Amount).FirstOrDefaultAsync();
    }

    public async Task<decimal> GetTodayExpenseAmount()
    {
        var today = DateTime.Today;
        var tomorrow = today.AddDays(1);
        return await context.Expenses.Where(x => x.ExpenseDate >= today && x.ExpenseDate < tomorrow).SumAsync(x => x.Amount);
    }

    public async Task<decimal> GetTotalExpenseAmount()
    {
        return await context.Expenses.SumAsync(x => x.Amount);
    }
}
