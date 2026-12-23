using DineDesk.DTO.SocialMediaDtos;
using FluentValidation;

namespace DineDesk.Business.Validations.SocialMedia;

public class UpdateSocialMediaValidator : AbstractValidator<UpdateSocialMediaDto>
{
    public UpdateSocialMediaValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Geçerli bir Id değeri giriniz.");

        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Platform başlığı boş geçilemez.")
            .MaximumLength(50).WithMessage("Platform başlığı en fazla 50 karakter olabilir.");

        RuleFor(x => x.Url)
            .NotEmpty().WithMessage("Bağlantı adresi boş geçilemez.")
            .Must(uri => Uri.TryCreate(uri, UriKind.Absolute, out _))
            .WithMessage("Geçerli bir URL adresi giriniz.");

        RuleFor(x => x.Icon)
            .NotEmpty().WithMessage("İkon sınıfı boş geçilemez.")
            .MaximumLength(100).WithMessage("İkon sınıfı en fazla 100 karakter olabilir.");
    }
}
