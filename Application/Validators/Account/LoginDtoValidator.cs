using Application.Dtos.User;
using FluentValidation;

namespace Application.Validators.Account
{
    public class LoginDtoValidator : AbstractValidator<LoginDto>
    {
        public LoginDtoValidator()
        {
            RuleFor(u => u.email).NotEmpty().EmailAddress();
            RuleFor(u => u.password).NotEmpty();
        }
    }
}
