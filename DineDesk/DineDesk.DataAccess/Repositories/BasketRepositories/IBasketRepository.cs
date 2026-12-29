using DineDesk.DataAccess.Repositories.GenericRepositories;
using DineDesk.Entity.Entities;

namespace DineDesk.DataAccess.Repositories.BasketRepositories;

public interface IBasketRepository : IRepository<Basket>
{
    Task<List<Basket>> GetBasketByMenuTableNumberAsync(int id);
    Task<Basket?> GetBasketByTableAndProductAsync(int menuTableId, int productId);
}
