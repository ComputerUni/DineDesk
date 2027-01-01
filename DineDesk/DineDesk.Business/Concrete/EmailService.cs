using DineDesk.Business.Abstract;
using DineDesk.Business.Base;
using DineDesk.Business.Options;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;

namespace DineDesk.Business.Concrete;

public class EmailService(IOptions<EmailOptions> options) : IEmailService
{
    private readonly EmailOptions _options = options.Value;
    public async Task<BaseResult<object>> SendEmailAsync(string toEmail, string subject, string body)
    {
        var email = new MimeMessage();
        email.From.Add(new MailboxAddress(_options.SenderName, _options.SenderEmail));
        email.To.Add(MailboxAddress.Parse(toEmail));
        email.Subject = subject;

        var builder = new BodyBuilder { HtmlBody = body };
        email.Body = builder.ToMessageBody();

        using var smtp = new SmtpClient();
        await smtp.ConnectAsync(_options.Host, _options.Port, SecureSocketOptions.StartTls);
        await smtp.AuthenticateAsync(_options.SenderEmail, _options.Password);
        await smtp.SendAsync(new SendRequest(email));
        await smtp.DisconnectAsync(true);
        return BaseResult<object>.Success();
    }
}
