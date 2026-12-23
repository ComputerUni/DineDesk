using DineDesk.DataAccess.Concrete;

namespace DineDesk.DataAccess.UnitOfWorks;

public class UnitOfWork(DineDeskContext _context) : IUnitOfWork
{
    public async Task<bool> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync() > 0;
    }
}
