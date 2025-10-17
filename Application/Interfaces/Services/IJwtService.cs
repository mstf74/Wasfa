using Application.Dtos.User;
using Application.Helpers;
using Domain.Enums;

namespace Application.Interfaces.Services
{
    public interface IJwtService
    {
        public Task<OperationResult<TokenDto>> GenerateToken(LoginResultDto userData);
        public Task<OperationResult<TokenDto>> ValidateAndRefreshToken(TokenDto reauestToken);
    }
}
