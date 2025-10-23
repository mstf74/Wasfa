using System.Text;
using Application.Dtos.Email;
using Application.Dtos.User;
using Application.Helpers;
using Application.Interfaces.Services;
using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Identity
{
    public class UserService : IUserService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IEmailService _emailService;

        public UserService(UserManager<ApplicationUser> userManager, IEmailService emailService)
        {
            _userManager = userManager;
            _emailService = emailService;
        }

        public async Task<UserResponseDto> GetById(int id)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user is null)
                return null;
            return new UserResponseDto()
            {
                email = user.Email,
                phoneNumber = user.PhoneNumber,
                userName = user.UserName,
                RegisterationDate = user.RegisterdAt,
            };
        }

        public async Task<int> GetIdByStripeCustomerID(string CustomerID)
        {
            var user = await _userManager.Users
                .Where(u => u.StripeUserId == CustomerID)
                .Select(u => u.Id)
                .FirstOrDefaultAsync();
            return user;
        }
        public async Task<OperationResult<RegistrationDto>> Register(RegistrationDto user)
        {
            if (user is null)
                return OperationResult<RegistrationDto>.FailureResult(new[] { "no user entered" });
            var existedPhoneNumber = await UniquePhoneNumber(user.phoneNumber);
            if (existedPhoneNumber is not null)
            {
                return OperationResult<RegistrationDto>.FailureResult(
                    existedPhoneNumber.Errors.Select(e => e.Description).ToArray()
                );
            }
            var newUser = new ApplicationUser()
            {
                UserName = user.userName,
                Email = user.email,
                PhoneNumber = user.phoneNumber,
                Role = user.Role,
            };
            // username and email uniquiness ais validated by the identity automatically
            var result = await _userManager.CreateAsync(newUser, user.password);
            if (!result.Succeeded)
                return OperationResult<RegistrationDto>.FailureResult(
                    result.Errors.Select(e => e.Description).ToArray()
                );
            await SendVerficationMail(newUser);
            return OperationResult<RegistrationDto>.SuccessResult(user);
        }

        public async Task<OperationResult<LoginResultDto>> Login(LoginDto userData)
        {
            var user = await _userManager.FindByEmailAsync(userData.email);
            if (user is null)
                return OperationResult<LoginResultDto>.FailureResult(new[] { "invalid email" });
            var result = await _userManager.CheckPasswordAsync(user, userData.password);
            if (!result)
                return OperationResult<LoginResultDto>.FailureResult(new[] { "invalid password" });
            if (!user.EmailConfirmed)
                return OperationResult<LoginResultDto>.FailureResult(
                    new[] { "Confirm your Email" }
                );

            var loginResult = new LoginResultDto()
            {
                email = user.Email,
                UserName = user.UserName,
                role = user.Role.ToString(),
                UserId = user.Id,
                StripeCostumerId = user.StripeUserId,
            };
            return OperationResult<LoginResultDto>.SuccessResult(loginResult);
        }

        public async Task<OperationResult<UpdateUserRequestDto>> Update(
            UpdateUserRequestDto userDto
        )
        {
            var user = await _userManager.FindByIdAsync(userDto.id.ToString());
            if (user is null)
                return OperationResult<UpdateUserRequestDto>.FailureResult(
                    new[] { "user does not exist" }
                );
            if (userDto.PhoneNumber is not null && user.PhoneNumber != userDto.PhoneNumber)
            {
                var existedPhoneNumber = await UniquePhoneNumber(userDto.PhoneNumber);
                if (existedPhoneNumber is not null)
                {
                    return OperationResult<UpdateUserRequestDto>.FailureResult(
                        existedPhoneNumber.Errors.Select(e => e.Description).ToArray()
                    );
                }
            }
            user.UserName = userDto.UserName ?? user.UserName;
            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
                return OperationResult<UpdateUserRequestDto>.FailureResult(
                    result.Errors.Select(e => e.Description).ToArray()
                );

            return OperationResult<UpdateUserRequestDto>.SuccessResult(userDto);
        }

        public async Task<OperationResult<string>> AddStripeUserId(string stripeUserId, int? userId)
        {
            var user = await _userManager.FindByIdAsync(userId.Value.ToString());
            if (user is null)
                return OperationResult<string>.FailureResult(new[] { "user does not exist" });
            user.StripeUserId = stripeUserId;
            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
                return OperationResult<string>.FailureResult(
                    result.Errors.Select(e => e.Description).ToArray()
                );
            return OperationResult<string>.SuccessResult(stripeUserId);
        }

        public async Task SendResetPasswordMail(string UserMail)
        {
            var user = await _userManager.FindByEmailAsync(UserMail);
            if (user is null)
                return;
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var EncodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));
            var emailData = new VerfivationEmailDto()
            {
                toEmail = user.Email,
                userId = user.Id,
                userName = user.UserName,
                verificationLink = EncodedToken,
                subject = "Reset Password",
                template = "forgot-password",
            };
            await _emailService.SendVerficationMailAsync(emailData);
        }

        public async Task<OperationResult<Object>> ResetPassword(
            int userId,
            string emailToken,
            string newPassword
        )
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user is null)
                return OperationResult<Object>.FailureResult(new[] { "no user found" });
            var passResult = await _userManager.CheckPasswordAsync(user, newPassword);
            if (passResult)
                return OperationResult<Object>.FailureResult(
                    new[] { "can't enter your old password" }
                );
            var token = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(emailToken));
            var result = await _userManager.ResetPasswordAsync(user, token, newPassword);
            if (!result.Succeeded)
                return OperationResult<Object>.FailureResult(
                    result.Errors.Select(e => e.Description).ToArray()
                );
            return OperationResult<Object>.SuccessResult(result);
        }

        public async Task<OperationResult<Object>> ConfirmEmail(int userId, string emailToken)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user is null)
                return OperationResult<Object>.FailureResult(new[] { "no user found" });
            var token = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(emailToken));
            var result = await _userManager.ConfirmEmailAsync(user, token);
            if (!result.Succeeded)
                return OperationResult<Object>.FailureResult(new[] { "verfication failed" });
            return OperationResult<Object>.SuccessResult(result);
        }

        private async Task SendVerficationMail(ApplicationUser user)
        {
            if (user is null)
                return;
            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            var EncodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));

            var emailData = new VerfivationEmailDto()
            {
                toEmail = user.Email,
                userId = user.Id,
                userName = user.UserName,
                verificationLink = EncodedToken,
                subject = "Verify Your Mail",
                template = "email-confirmation",
            };
            await _emailService.SendVerficationMailAsync(emailData);
        }

        private async Task<IdentityResult> UniquePhoneNumber(string phoneNumber)
        {
            var result = await _userManager.Users.AnyAsync(x => x.PhoneNumber == phoneNumber);
            if (result)
            {
                return IdentityResult.Failed(
                    new IdentityError()
                    {
                        Code = "Duplicated PhoneNumber",
                        Description = "Phone number is taken by another user",
                    }
                );
            }
            return null;
        }
    }
}
