using DineDesk.DTO.ExpenseDtos;
using FluentValidation;

namespace DineDesk.Business.Validations.Expense;

public class UpdateExpenseValidator : AbstractValidator<UpdateExpenseDto>
{
    public UpdateExpenseValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Geçersiz gider ID'si.");

        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Gider başlığı boş geçilemez.")
            .MinimumLength(3).WithMessage("Gider başlığı en az 3 karakter olmalıdır.")
            .MaximumLength(100).WithMessage("Gider başlığı en fazla 100 karakter olabilir.");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Gider açıklaması boş geçilemez.")
            .MinimumLength(5).WithMessage("Gider açıklaması en az 5 karakter olmalıdır.")
            .MaximumLength(500).WithMessage("Gider açıklaması en fazla 500 karakter olabilir.");

        RuleFor(x => x.Category)
            .IsInEnum().WithMessage("Lütfen geçerli bir gider kategorisi seçiniz.");

        RuleFor(x => x.Amount)
            .GreaterThan(0).WithMessage("Gider tutarı 0'dan büyük olmalıdır.")
            .LessThanOrEqualTo(1_000_000).WithMessage("Gider tutarı 1.000.000 ₺'den büyük olamaz.");

        RuleFor(x => x.ExpenseDate)
            .NotEmpty().WithMessage("Gider tarihi boş geçilemez.")
            .LessThanOrEqualTo(_ => DateTime.Now.AddDays(1))
            .WithMessage("Gider tarihi gelecekte bir tarih olamaz.");
    }
}
