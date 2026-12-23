using DineDesk.DTO.DiscountDtos;
using FluentValidation;

namespace DineDesk.Business.Validations.Discount;

public class UpdateDiscountValidator : AbstractValidator<UpdateDiscountDto>
{
    public UpdateDiscountValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Geçerli bir Id değeri giriniz.");

        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("İndirim başlığı boş geçilemez.")
            .MaximumLength(150).WithMessage("İndirim başlığı en fazla 150 karakter olabilir.");

        RuleFor(x => x.Amount)
            .NotEmpty().WithMessage("İndirim oranı/miktarı boş geçilemez.")
            .MaximumLength(50).WithMessage("İndirim oranı en fazla 50 karakter olabilir.");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Açıklama boş geçilemez.")
            .MaximumLength(500).WithMessage("Açıklama en fazla 500 karakter olabilir.");

        RuleFor(x => x.ImageUrl)
            .NotEmpty().WithMessage("Görsel URL alanı boş geçilemez.");
    }
}
