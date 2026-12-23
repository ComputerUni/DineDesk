using DineDesk.Entity.Common;

namespace DineDesk.DataAccess.Repositories.GenericRepositories;

public interface IRepository<TEntity> where TEntity : BaseEntity 
{
    Task<List<TEntity>> GetAllAsync();
    Task<TEntity> GetByIdAsync(int id);
    Task CreateAsync(TEntity entity);
    void Update(TEntity entity);
    void Delete(TEntity entity);
}
