using DineDesk.DTO.TestimonialDtos;
using FluentValidation;

namespace DineDesk.Business.Validations.Testimonial;

public class UpdateTestimonialValidator : AbstractValidator<UpdateTestimonialDto>
{
    public UpdateTestimonialValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Geçerli bir Id değeri giriniz.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Müşteri adı boş geçilemez.")
            .MinimumLength(3).WithMessage("Müşteri adı en az 3 karakter olmalıdır.")
            .MaximumLength(100).WithMessage("Müşteri adı en fazla 100 karakter olabilir.");

        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Unvan/Başlık alanı boş geçilemez.")
            .MaximumLength(100).WithMessage("Unvan/Başlık en fazla 100 karakter olabilir.");

        RuleFor(x => x.Comment)
            .NotEmpty().WithMessage("Yorum alanı boş geçilemez.")
            .MinimumLength(10).WithMessage("Yorum en az 10 karakter olmalıdır.")
            .MaximumLength(500).WithMessage("Yorum en fazla 500 karakter olabilir.");

        RuleFor(x => x.ImageUrl)
            .NotEmpty().WithMessage("Görsel URL alanı boş geçilemez.");
    }
}
