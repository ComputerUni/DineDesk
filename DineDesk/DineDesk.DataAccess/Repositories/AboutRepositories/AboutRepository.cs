using DineDesk.DataAccess.Concrete;
using DineDesk.DataAccess.Repositories.GenericRepositories;
using DineDesk.Entity.Entities;

namespace DineDesk.DataAccess.Repositories.AboutRepositories;

public class AboutRepository(DineDeskContext context) : GenericRepository<About>(context), IAboutRepository
{
}
