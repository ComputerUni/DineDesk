using DineDesk.Business.Base;
using DineDesk.Entity.Entities;

namespace DineDesk.Business.Abstract;

public interface IMenuTableService : IGenericService<MenuTable>
{
    Task<int> GetMenuTableCount();
    Task<BaseResult<MenuTable?>> GetMenuTableWithBasketsByIdAsync(int id);
}
