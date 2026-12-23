using DineDesk.DTO.ProductDtos;
using FluentValidation;

namespace DineDesk.Business.Validations.Product;

public class UpdateProductValidator : AbstractValidator<UpdateProductDto>
{
    public UpdateProductValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Geçerli bir Id değeri giriniz.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Ürün adı boş geçilemez.")
            .MinimumLength(2).WithMessage("Ürün adı en az 2 karakter olmalıdır.")
            .MaximumLength(150).WithMessage("Ürün adı en fazla 150 karakter olabilir.");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Ürün açıklaması boş geçilemez.")
            .MaximumLength(500).WithMessage("Ürün açıklaması en fazla 500 karakter olabilir.");

        RuleFor(x => x.Price)
            .GreaterThan(0).WithMessage("Ürün fiyatı 0'dan büyük olmalıdır.");

        RuleFor(x => x.ImageUrl)
            .NotEmpty().WithMessage("Ürün görseli boş geçilemez.");

        RuleFor(x => x.CategoryId)
            .GreaterThan(0).WithMessage("Lütfen geçerli bir kategori seçiniz.");
    }
}
