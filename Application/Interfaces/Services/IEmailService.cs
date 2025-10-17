using Application.Dtos.Email;

namespace Application.Interfaces.Services
{
    public interface IEmailService
    {
        public Task<bool> SendVerficationMailAsync(VerfivationEmailDto emailData);
    }
}
