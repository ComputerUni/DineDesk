using DineDesk.DataAccess.Repositories.GenericRepositories;
using DineDesk.Entity.Entities;

namespace DineDesk.DataAccess.Repositories.MenuTableRepositories;

public interface IMenuTableRepository : IRepository<MenuTable>
{
    Task<int> MenuTableCount();
}
