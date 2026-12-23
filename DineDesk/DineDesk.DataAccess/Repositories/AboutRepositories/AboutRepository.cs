using DineDesk.DataAccess.Concrete;
using DineDesk.DataAccess.Repositories.GenericRepositories;
using DineDesk.Entity.Entities;

namespace DineDesk.DataAccess.Repositories.AboutRepositories;

public class AboutRepository(DineDeskContext context) : GenericRepository<About>(context), IAboutRepository
{
    public Task CreateAsync(About entity)
    {
        throw new NotImplementedException();
    }

    public void Delete(About entity)
    {
        throw new NotImplementedException();
    }

    public Task<List<About>> GetAllAsync()
    {
        throw new NotImplementedException();
    }

    public Task<About> GetByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public void Update(About entity)
    {
        throw new NotImplementedException();
    }
}
