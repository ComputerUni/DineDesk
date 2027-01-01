using DineDesk.Business.Abstract;
using DineDesk.Business.Base;
using DineDesk.Business.Helpers;
using DineDesk.DTO.UserDtos;
using DineDesk.Entity.Entities;
using Microsoft.AspNetCore.Identity;

namespace DineDesk.Business.Concrete;

public class UserService(UserManager<AppUser> _userManager, ITokenService _tokenService, IEmailService _emailService) : IUserService
{
    public async Task<BaseResult<object>> ChangePasswordAsync(int userId, ChangePasswordDto dto)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if(user is null)
        {
            return BaseResult<object>.Fail("Kullanıcı bulunamadı.");
        }
        var result = await _userManager.ChangePasswordAsync(user, dto.CurrentPassword, dto.NewPassword);
        if(!result.Succeeded)
        {
            return BaseResult<object>.Fail(result.Errors);
        }
        return BaseResult<object>.Success("Parolanız başarıyla güncellendi.");
    }

    public async Task<BaseResult<object>> ConfirmEmailAsync(ConfirmEmailDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);
        if(user is null)
        {
            return BaseResult<object>.Fail("Kullanıcı bulunamadı.");
        }
        if(user.EmailConfirmed)
        {
            return BaseResult<object>.Fail("Bu e-posta adresi zaten doğrulanmış.");
        }
        var isValid = await _userManager.VerifyUserTokenAsync(user, TokenOptions.DefaultEmailProvider, UserManager<AppUser>.ConfirmEmailTokenPurpose, dto.Code);
        if(!isValid)
        {
            return BaseResult<object>.Fail("Doğrulama kodu geçersiz veya süresi dolmuş");
        }
        user.EmailConfirmed = true;
        await _userManager.UpdateAsync(user);
        await _userManager.UpdateSecurityStampAsync(user);
        return BaseResult<object>.Success("E-posta adresiniz başarıyla doğrulanmıştır.");
    }

    public async Task<BaseResult<object>> ForgotPasswordAsync(ForgotPasswordDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);
        if(user is null)
        {
            return BaseResult<object>.Fail("Bu e-posta adresine kayıtlı kullanıcı bulunamadı.");
        }
        var code = await _userManager.GenerateUserTokenAsync(user, TokenOptions.DefaultEmailProvider, UserManager<AppUser>.ResetPasswordTokenPurpose);
        var htmlBody = EmailTemplates.GetForgotPasswordTemplate(user.Name, code);
        await _emailService.SendEmailAsync(user.Email!, "DineDesk - Şifre Sıfırlama Kodu", htmlBody);
        return BaseResult<object>.Success("Şifre sıfırlama kodu e-posta adresinize gönderildi.");
    }

    public Task<BaseResult<UserProfileDto>> GetProfileAsync(int userId)
    {
        throw new NotImplementedException();
    }

    public async Task<BaseResult<string>> LoginAsync(LoginDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.UserNameOrEmail) ?? await _userManager.FindByNameAsync(dto.UserNameOrEmail);
        if(user is null)
        {
            return BaseResult<string>.Fail("Kullanıcı adı/e-posta veya şifre hatalı.");
        }
        if(!user.EmailConfirmed)
        {
            return BaseResult<string>.Fail("E-posta adresiniz henüz doğrulanmamıştır.");
        }
        var passwordCheck = await _userManager.CheckPasswordAsync(user, dto.Password);
        if (!passwordCheck)
        {
            return BaseResult<string>.Fail("Kullanıcı adı/e-posta veya şifre hatalı.");
        }
        return await _tokenService.GenerateTokenAsync(user);
    }

    public async Task<BaseResult<object>> RegisterAsync(RegisterDto dto)
    {
        var newUser = new AppUser
        {
            Name = dto.Name,
            Surname = dto.Surname,
            UserName = dto.UserName,
            Email = dto.Email,
        };
        var result = await _userManager.CreateAsync(newUser, dto.Password);
        if (!result.Succeeded)
        {
            return BaseResult<object>.Fail(result.Errors);
        }
        await _userManager.AddToRoleAsync(newUser, "User");
        await SendEmailConfirmationCodeAsync(newUser);
        return BaseResult<object>.Success("Kayıt başarılı. Doğrulama kodu e-posta adresinize gönderildi.");
    }

    public Task<BaseResult<object>> ResendEmailConfirmationAsync(string email)
    {
        throw new NotImplementedException();
    }

    public async Task<BaseResult<object>> ResetPasswordAsync(ResetPasswordDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);
        if(user is null)
        {
            return BaseResult<object>.Fail("Kullanıcı bulunamadı");
        }
        var isValid = await _userManager.VerifyUserTokenAsync(user, TokenOptions.DefaultEmailProvider, UserManager<AppUser>.ResetPasswordTokenPurpose, dto.Code);
        if (!isValid)
        {
            return BaseResult<object>.Fail("Sıfırlama kodu geçersiz veya süresi dolmuş.");
        }
        var resetToken = await _userManager.GeneratePasswordResetTokenAsync(user);
        var result = await _userManager.ResetPasswordAsync(user, resetToken, dto.NewPassword);
        if (!result.Succeeded)
        {
            return BaseResult<object>.Fail(result.Errors);
        }
        await _userManager.UpdateSecurityStampAsync(user);
        return BaseResult<object>.Success("Parolanız başarıyla sıfırlandı.");
    }

    public Task<BaseResult<string>> UpdateProfileAsync(int userId, UpdateProfileDto dto)
    {
        throw new NotImplementedException();
    }

    private async Task SendEmailConfirmationCodeAsync(AppUser appUser)
    {
        var code = await _userManager.GenerateUserTokenAsync(appUser, TokenOptions.DefaultEmailProvider, UserManager<AppUser>.ConfirmEmailTokenPurpose);
        var htmlBody = EmailTemplates.GetEmailVerificationTemplate(appUser.Name, code);
        await _emailService.SendEmailAsync(appUser.Email!, "DineDesk - E-Posta Doğrulama Kodu", htmlBody);
    }
}
