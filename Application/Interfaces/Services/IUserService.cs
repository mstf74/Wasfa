using Application.Dtos.User;
using Application.Helpers;

namespace Application.Interfaces.Services
{
    public interface IUserService
    {
        public Task<UserResponseDto> GetById(int id);
        public Task<int> GetIdByStripeCustomerID(string CustomerID);
        public Task<OperationResult<RegistrationDto>> Register(RegistrationDto user);
        public Task<OperationResult<LoginResultDto>> Login(LoginDto user);
        public Task<OperationResult<Object>> ConfirmEmail(int userId, string emailToken);
        public Task<OperationResult<UpdateUserRequestDto>> Update(UpdateUserRequestDto userDto);
        public Task<OperationResult<string>> AddStripeUserId(string stripeUserId, int? userId);
        public Task SendResetPasswordMail(string UserMail);
        public Task<OperationResult<Object>> ResetPassword(
            int userId,
            string emailToken,
            string newPassword
        );
    }
}
