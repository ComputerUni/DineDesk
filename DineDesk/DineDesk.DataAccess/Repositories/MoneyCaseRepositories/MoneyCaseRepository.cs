using DineDesk.DataAccess.Concrete;
using DineDesk.DataAccess.Repositories.GenericRepositories;
using DineDesk.Entity.Entities;
using Microsoft.EntityFrameworkCore;

namespace DineDesk.DataAccess.Repositories.MoneyCaseRepositories;

public class MoneyCaseRepository(DineDeskContext context) : GenericRepository<MoneyCase>(context), IMoneyCaseRepository
{
    public async Task<decimal> TotalMoneyCaseAmount()
    {
        return await context.MoneyCases.Select(x => x.TotalAmount).FirstOrDefaultAsync();
    }
}
