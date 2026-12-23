using DineDesk.DTO.AboutDtos;
using FluentValidation;

namespace DineDesk.Business.Validations.About;

public class UpdateAboutValidator : AbstractValidator<UpdateAboutDto>
{
    public UpdateAboutValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Id alanı boş geçilemez");

        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Başlık alanı boş geçilemez.")
            .MaximumLength(100).WithMessage("Başlık en fazla 100 karakter olabilir.");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Açıklama alanı boş geçilemez.")
            .MaximumLength(500).WithMessage("Açıklama en fazla 500 karakter olabilir.");

        RuleFor(x => x.ImageUrl)
            .NotEmpty().WithMessage("Görsel yolu boş geçilemez.");
    }
}
