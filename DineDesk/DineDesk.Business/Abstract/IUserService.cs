using DineDesk.Business.Base;
using DineDesk.DTO.UserDtos;

namespace DineDesk.Business.Abstract;

public interface IUserService
{
    Task<BaseResult<object>> RegisterAsync(RegisterDto dto);
    Task<BaseResult<string>> LoginAsync(LoginDto dto);
    Task<BaseResult<object>> ResendEmailConfirmationAsync(string email);
    Task<BaseResult<object>> ConfirmEmailAsync(ConfirmEmailDto dto);
    Task<BaseResult<object>> ForgotPasswordAsync(ForgotPasswordDto dto);
    Task<BaseResult<object>> ResetPasswordAsync(ResetPasswordDto dto);
    Task<BaseResult<object>> ChangePasswordAsync(int userId, ChangePasswordDto dto);
    Task<BaseResult<UserProfileDto>> GetProfileAsync(int userId);
    Task<BaseResult<string>> UpdateProfileAsync(int userId, UpdateProfileDto dto);

}
