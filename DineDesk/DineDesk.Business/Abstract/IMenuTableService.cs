using DineDesk.Entity.Entities;

namespace DineDesk.Business.Abstract;

public interface IMenuTableService : IGenericService<MenuTable>
{
    Task<int> GetMenuTableCount();
}
