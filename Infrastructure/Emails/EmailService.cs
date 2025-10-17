using Application.Dtos.Email;
using Application.Interfaces.Services;
using Application.Settings;
using FluentEmail.Core;
using FluentEmail.Core.Models;
using Microsoft.Extensions.Options;

namespace Infrastructure.Emails
{
    public class EmailService : IEmailService
    {
        private readonly IFluentEmail _fluentEmail;
        private readonly AppUrls _appUrls;

        public EmailService(IFluentEmail fluentEmail, IOptions<AppUrls> appUrls)
        {
            _fluentEmail = fluentEmail;
            _appUrls = appUrls.Value;
        }

        public async Task<bool> SendVerficationMailAsync(VerfivationEmailDto emailData)
        {
            emailData.verificationLink =
                $"{_appUrls.FrontendBase}/auth/{emailData.template}/?userId={emailData.userId}&token={emailData.verificationLink}";
            var result = await _fluentEmail
                .To(emailData.toEmail)
                .Subject(emailData.subject)
                .UsingTemplateFromFile(
                    Path.Combine(
                        Directory.GetParent(Directory.GetCurrentDirectory())!.FullName,
                        "Infrastructure",
                        "Emails",
                        "Templates",
                        $"{emailData.template}.cshtml"
                    ),
                    emailData
                )
                .SendAsync();
            return result.Successful;
        }
    }
}
