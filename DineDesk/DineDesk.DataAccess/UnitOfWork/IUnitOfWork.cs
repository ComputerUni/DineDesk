namespace DineDesk.DataAccess.UnitOfWork;

public interface IUnitOfWork
{
    Task<bool> SaveChangesAsync();
}
