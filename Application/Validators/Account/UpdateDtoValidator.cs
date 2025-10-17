using Application.Dtos.User;
using FluentValidation;

namespace Application.Validators.Account
{
    public class UpdateDtoValidator : AbstractValidator<UpdateUserRequestDto>
    {
        public UpdateDtoValidator()
        {
            RuleFor(r => r.PhoneNumber)
            .Must(ValidPhoneForm)
                .WithErrorCode("invalid Phone Form")
                .WithMessage("invalid phone number")
                .Length(11)
                .When(r => !string.IsNullOrWhiteSpace(r.PhoneNumber));
        }

        public bool ValidPhoneForm(string? phoneNumber)
            => int.TryParse(phoneNumber, out _);
    }
}
