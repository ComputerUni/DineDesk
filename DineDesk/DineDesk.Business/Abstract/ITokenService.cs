using DineDesk.Business.Base;
using DineDesk.Entity.Entities;

namespace DineDesk.Business.Abstract;

public interface ITokenService
{
    Task<BaseResult<string>> GenerateTokenAsync(AppUser user);
}
