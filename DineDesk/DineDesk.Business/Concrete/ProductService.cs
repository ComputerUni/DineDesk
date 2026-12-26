using DineDesk.Business.Abstract;
using DineDesk.Business.Base;
using DineDesk.DataAccess.Repositories.ProductRepositories;
using DineDesk.DataAccess.UnitOfWorks;
using DineDesk.Entity.Entities;

namespace DineDesk.Business.Concrete;

public class ProductService(IProductRepository _repository, IUnitOfWork _unitOfWork) : IProductService
{
    public async Task<BaseResult<object>> CreateAsync(Product entity)
    {
        await _repository.CreateAsync(entity);
        await _unitOfWork.SaveChangesAsync();
        return BaseResult<object>.Success(entity);
    }

    public async Task<BaseResult<object>> DeleteAsync(Product entity)
    {
        _repository.Delete(entity);
        await _unitOfWork.SaveChangesAsync();
        return BaseResult<object>.Success("Ürün bilgisi başarıyla silindi.");
    }

    public async Task<BaseResult<List<Product>>> GetAllAsync()
    {
        var values = await _repository.GetAllAsync();
        return BaseResult<List<Product>>.Success(values);
    }

    public async Task<decimal> GetAverageProductPrice()
    {
        return await _repository.AverageProductPrice();
    }

    public async Task<BaseResult<Product>> GetByIdAsync(int id)
    {
        var value = await _repository.GetByIdAsync(id);
        if (value is null)
        {
            return BaseResult<Product>.Fail("Bu ID'ye ait ürün bilgisi bulunamadı.");
        }
        return BaseResult<Product>.Success(value);
    }

    public async Task<int> GetProductCountAsync()
    {
        return await _repository.ProductCount();
    }

    public async Task<int> GetProductCountByCategoryNameHamburger()
    {
        return await _repository.ProductCountByCategoryNameHamburger();
    }

    public async Task<int> GetProductCountByCategoryNamePizza()
    {
        return await _repository.ProductCountByCategoryNamePizza();
    }

    public async Task<BaseResult<List<Product>>> GetProductsWithCategories()
    {
        var products = await _repository.GetProductsWithCategories();
        return BaseResult<List<Product>>.Success(products);
    }

    public async Task<string> GetProductNameByMaxPrice()
    {
        return await _repository.ProductNameByMaxPrice();
    }

    public async Task<string> GetProductNameByMinPrice()
    {
        return await _repository.ProductNameByMinPrice();
    }

    public async Task<BaseResult<object>> UpdateAsync(Product entity)
    {
        var product = await _repository.GetByIdAsync(entity.Id);
        if (product is null)
        {
            return BaseResult<object>.Fail("Bu ID'ye ait ürün bilgisi bulunamadı.");
        }
        _repository.Update(entity);
        await _unitOfWork.SaveChangesAsync();
        return BaseResult<object>.Success("Ürün bilgisi başarıyla güncellendi");
    }

    public async Task<decimal> GetAverageHamburgerPrice()
    {
        return await _repository.AverageHamburgerPrice();
    }

}
