namespace DineDesk.DataAccess.UnitOfWorks;

public interface IUnitOfWork
{
    Task<bool> SaveChangesAsync();
}
