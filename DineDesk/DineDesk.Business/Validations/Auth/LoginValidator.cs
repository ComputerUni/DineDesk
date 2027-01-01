using DineDesk.DTO.UserDtos;
using FluentValidation;

namespace DineDesk.Business.Validations.Auth;

public class LoginValidator : AbstractValidator<LoginDto>
{
    public LoginValidator()
    {
        RuleFor(x => x.UserNameOrEmail)
            .NotEmpty().WithMessage("Kullanıcı adı veya e-posta adresi boş bırakılamaz.");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Şifre boş bırakılamaz.");
    }
}
