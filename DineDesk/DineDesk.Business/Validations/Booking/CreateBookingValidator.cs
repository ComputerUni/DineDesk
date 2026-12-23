using DineDesk.DTO.BookingDtos;
using FluentValidation;

namespace DineDesk.Business.Validations.Booking;

public class CreateBookingValidator : AbstractValidator<CreateBookingDto>
{
    public CreateBookingValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Ad Soyad alanı boş geçilemez.")
            .MinimumLength(3).WithMessage("Ad Soyad en az 3 karakter olmalıdır.")
            .MaximumLength(100).WithMessage("Ad Soyad en fazla 100 karakter olabilir.");

        RuleFor(x => x.Phone)
            .NotEmpty().WithMessage("Telefon numarası boş geçilemez.")
            .Matches(@"^[0-9+\s()-]{10,20}$").WithMessage("Geçerli bir telefon numarası giriniz.");

        RuleFor(x => x.Mail)
            .NotEmpty().WithMessage("E-posta adresi boş geçilemez.")
            .EmailAddress().WithMessage("Geçerli bir e-posta adresi giriniz.");

        RuleFor(x => x.Person)
            .GreaterThan(0).WithMessage("Kişi sayısı en az 1 olmalıdır.")
            .LessThanOrEqualTo(50).WithMessage("Tek seferde en fazla 50 kişilik rezervasyon yapılabilir.");

        RuleFor(x => x.Date)
            .NotEmpty().WithMessage("Rezervasyon tarihi boş geçilemez.")
            .GreaterThanOrEqualTo(DateTime.Today).WithMessage("Geçmiş bir tarihe rezervasyon yapılamaz.");
    }
}
