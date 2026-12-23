using DineDesk.DTO.ContactDtos;
using FluentValidation;

namespace DineDesk.Business.Validations.Contact;

public class CreateContactValidator : AbstractValidator<CreateContactDto>
{
    public CreateContactValidator()
    {
        RuleFor(x => x.Location)
            .NotEmpty().WithMessage("Konum bilgisi boş geçilemez.")
            .MaximumLength(250).WithMessage("Konum bilgisi en fazla 250 karakter olabilir.");

        RuleFor(x => x.Phone)
            .NotEmpty().WithMessage("Telefon numarası boş geçilemez.")
            .Matches(@"^[0-9+\s()-]{10,20}$").WithMessage("Geçerli bir telefon numarası giriniz.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("E-posta adresi boş geçilemez.")
            .EmailAddress().WithMessage("Geçerli bir e-posta adresi giriniz.")
            .MaximumLength(150).WithMessage("E-posta adresi en fazla 150 karakter olabilir.");

        RuleFor(x => x.FooterDescription)
            .NotEmpty().WithMessage("Alt bilgi açıklaması boş geçilemez.")
            .MaximumLength(500).WithMessage("Alt bilgi açıklaması en fazla 500 karakter olabilir.");

        RuleFor(x => x.OpenDays)
            .NotEmpty().WithMessage("Açık günler bilgisi boş geçilemez.")
            .MaximumLength(100).WithMessage("Açık günler bilgisi en fazla 100 karakter olabilir.");

        RuleFor(x => x.OpenHours)
            .NotEmpty().WithMessage("Çalışma saatleri bilgisi boş geçilemez.")
            .MaximumLength(100).WithMessage("Çalışma saatleri bilgisi en fazla 100 karakter olabilir.");
    }
}
