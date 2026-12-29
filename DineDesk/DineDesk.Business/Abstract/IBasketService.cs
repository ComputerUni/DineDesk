using DineDesk.Business.Base;
using DineDesk.Entity.Entities;

namespace DineDesk.Business.Abstract;

public interface IBasketService : IGenericService<Basket>
{
    Task<BaseResult<List<Basket>>> GetBasketByMenuTableNumber(int id);
    Task<BaseResult<object>> AddToBasket(Basket basket);
    Task<BaseResult<object>> IncreaseCount(int basketId);
    Task<BaseResult<object>> DecreaseCount(int basketId);
    Task<BaseResult<object>> RemoveBasketItem(int id);
}
