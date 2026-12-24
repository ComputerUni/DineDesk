using DineDesk.DataAccess.Concrete;
using DineDesk.Entity.Common;
using Microsoft.EntityFrameworkCore;

namespace DineDesk.DataAccess.Repositories.GenericRepositories;

public class GenericRepository<TEntity>(DineDeskContext _context) : IRepository<TEntity> where TEntity : BaseEntity
{
    protected readonly DbSet<TEntity> _table = _context.Set<TEntity>();

    public async Task CreateAsync(TEntity entity)
    {
        await _table.AddAsync(entity);
    }

    public void Delete(TEntity entity)
    {
        _table.Remove(entity);
    }

    public async Task<List<TEntity>> GetAllAsync()
    {
        return await _table.AsNoTracking().ToListAsync();
    }

    public async Task<TEntity> GetByIdAsync(int id)
    {
        return await _table.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    }

    public void Update(TEntity entity)
    {
        _table.Update(entity);
    }
}
