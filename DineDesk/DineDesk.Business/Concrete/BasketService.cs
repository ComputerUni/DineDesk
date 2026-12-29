using DineDesk.Business.Abstract;
using DineDesk.Business.Base;
using DineDesk.DataAccess.Repositories.BasketRepositories;
using DineDesk.DataAccess.Repositories.MenuTableRepositories;
using DineDesk.DataAccess.Repositories.ProductRepositories;
using DineDesk.DataAccess.UnitOfWorks;
using DineDesk.Entity.Entities;

namespace DineDesk.Business.Concrete;

public class BasketService(IBasketRepository _repository, IMenuTableRepository _menuRepository, IProductRepository _productRepository, IUnitOfWork _unitOfWork) : IBasketService
{
    public async Task<BaseResult<object>> AddToBasket(Basket basket)
    {
        var product = await _productRepository.GetByIdAsync(basket.ProductId);
        if (product == null)
        {
            return BaseResult<object>.Fail("Ürün bulunamadı.");
        }

        basket.MenuTableId = basket.MenuTableId == 0 ? 2 : basket.MenuTableId;
        basket.Price = product.Price;

        var existingItem = await _repository.GetBasketByTableAndProductAsync(basket.MenuTableId, basket.ProductId);
        if(existingItem != null)
        {
            existingItem.Count += 1;
            existingItem.TotalPrice = existingItem.Count * existingItem.Price;
            _repository.Update(existingItem);
            await _unitOfWork.SaveChangesAsync();
            return BaseResult<object>.Success();
        }
        else
        {
            basket.Count = 1;
            basket.TotalPrice = basket.Price;
            await _repository.CreateAsync(basket);
        }

        var menuTable = await _menuRepository.GetByIdAsync(basket.MenuTableId);
        if(menuTable != null && !menuTable.Status)
        {
            menuTable.Status = true;
            _menuRepository.Update(menuTable);
        }

        await _unitOfWork.SaveChangesAsync();
        return BaseResult<object>.Success();
    }

    public async Task<BaseResult<object>> CreateAsync(Basket entity)
    {
        await _repository.CreateAsync(entity);
        await _unitOfWork.SaveChangesAsync();
        return BaseResult<object>.Success(entity);
    }

    public async Task<BaseResult<object>> DecreaseCount(int basketId)
    {
        var item = await _repository.GetByIdAsync(basketId);
        if (item == null)
        {
            return BaseResult<object>.Fail("Sepet ögesi bulunamadı.");
        }
        if(item.Count > 1)
        {
            item.Count -= 1;
            item.TotalPrice = item.Count * item.Price;
            _repository.Update(item);
            await _unitOfWork.SaveChangesAsync();
        }
        else
        {
            _repository.Delete(item);
            await _unitOfWork.SaveChangesAsync();
        }

        var remainingItems = await _repository.GetBasketByMenuTableNumberAsync(item.MenuTableId);
        if(!remainingItems.Any() && item.MenuTable != null && item.MenuTable.Status)
        {
            item.MenuTable.Status = false;
            _menuRepository.Update(item.MenuTable);
            await _unitOfWork.SaveChangesAsync();
        }


        return BaseResult<object>.Success();
    }

    public async Task<BaseResult<object>> DeleteAsync(Basket entity)
    {
        _repository.Delete(entity);
        await _unitOfWork.SaveChangesAsync();
        return BaseResult<object>.Success("Sepet bilgisi başarıyla silindi.");
    }

    public Task<BaseResult<List<Basket>>> GetAllAsync()
    {
        throw new NotImplementedException();
    }

    public async Task<BaseResult<List<Basket>>> GetBasketByMenuTableNumber(int id)
    {
        var values = await _repository.GetBasketByMenuTableNumberAsync(id);
        return BaseResult<List<Basket>>.Success(values);
    }

    public async Task<BaseResult<Basket>> GetByIdAsync(int id)
    {
        var value = await _repository.GetByIdAsync(id);
        if (value is null)
        {
            return BaseResult<Basket>.Fail("Bu ID'ye ait sepet bilgisi bulunamadı.");
        }
        return BaseResult<Basket>.Success(value);
    }

    public async Task<BaseResult<object>> IncreaseCount(int basketId)
    {
        var item = await _repository.GetByIdAsync(basketId);
        if(item == null)
        {
            return BaseResult<object>.Fail("Sepet ögesi bulunamadı.");
        }
        item.Count += 1;
        item.TotalPrice = item.Count * item.Price;
        _repository.Update(item);
        await _unitOfWork.SaveChangesAsync();
        return BaseResult<object>.Success();
    }

    public async Task<BaseResult<object>> RemoveBasketItem(int id)
    {
        var basketItem = await _repository.GetByIdAsync(id);
        if(basketItem is null)
        {
            return BaseResult<object>.Fail("Sepet ögesi bulunamadı.");
        }

        var menuTableId = basketItem.MenuTableId;
        _repository.Delete(basketItem);
        await _unitOfWork.SaveChangesAsync();

        var remainingItems = await _repository.GetBasketByMenuTableNumberAsync(menuTableId);
        if(remainingItems is null || !remainingItems.Any())
        {
            var menuTable = await _menuRepository.GetByIdAsync(menuTableId);
            if(menuTable != null && menuTable.Status)
            {
                menuTable.Status = false;
                _menuRepository.Update(menuTable);
                await _unitOfWork.SaveChangesAsync();
            }
        }

        return BaseResult<object>.Success();
    }

    public async Task<BaseResult<object>> UpdateAsync(Basket entity)
    {
        var basket = await _repository.GetByIdAsync(entity.Id);
        if (basket is null)
        {
            return BaseResult<object>.Fail("Bu ID'ye ait sepet bilgisi bulunamadı.");
        }
        _repository.Update(entity);
        await _unitOfWork.SaveChangesAsync();
        return BaseResult<object>.Success("Sepet bilgisi başarıyla güncellendi");
    }
}
