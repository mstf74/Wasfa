using Application.Dtos.User;
using Domain.Enums;
using FluentValidation;

namespace Application.Validators.Account
{
    public class RegistrationDtoValidator : AbstractValidator<RegistrationDto>
    {
        public RegistrationDtoValidator()
        {
            RuleFor(r => r.email)
                .NotEmpty()
                .EmailAddress();
            RuleFor(r => r.userName)
                .NotEmpty();
            RuleFor(r => r.Role)
                .Must(ValidRole)
                .WithMessage("Enter a valid Role");
            RuleFor(r => r.password).NotEmpty();
            RuleFor(r => r.phoneNumber)
                .NotEmpty()
                .Must(ValidPhoneForm)
                .WithErrorCode("invalid Phone Form")
                .WithMessage("invalid phone number")
                .Length(11);
        }

        public bool ValidRole(Roles role)
            => role == Roles.User || role == Roles.Admin;

        public bool ValidPhoneForm(string phoneNumber)
            => int.TryParse(phoneNumber, out _);
    }
}
