using DineDesk.Business.Base;

namespace DineDesk.Business.Abstract;

public interface IEmailService
{
    Task<BaseResult<object>> SendEmailAsync(string toEmail, string subject, string body);
}
