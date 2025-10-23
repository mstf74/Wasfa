using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Application.Dtos.User;
using Application.Helpers;
using Application.Interfaces.Repositries;
using Application.Interfaces.Services;
using Application.Settings;
using Domain.Entities;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Infrastructure.Identity
{
    public class JwtService : IJwtService
    {
        private readonly IGenericRepo<RefreshToken> _refrrshTokenRepo;
        IGenericRepo<ApplicationUser> _userRepo;
        private readonly JwtSettings _jwtSettings;

        public JwtService(
            IGenericRepo<RefreshToken> refreshTokenRepo,
            IGenericRepo<ApplicationUser> userRepo,
            IOptions<JwtSettings> jwtSettings
        )
        {
            _refrrshTokenRepo = refreshTokenRepo;
            _userRepo = userRepo;
            _jwtSettings = jwtSettings.Value;
        }

        public async Task<OperationResult<TokenDto>> GenerateToken(LoginResultDto userData)
        {
            var secretKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Key));
            var cred = new SigningCredentials(secretKey, SecurityAlgorithms.HmacSha256);
            int expiaryMinutes = _jwtSettings.Expiary;
            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, userData.UserId.ToString()),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(JwtRegisteredClaimNames.Email, userData.email),
                new Claim(JwtRegisteredClaimNames.Name, userData.UserName),
                new Claim("StripeCostumerId", userData.StripeCostumerId ?? ""),
                new Claim(ClaimTypes.Role, userData.role.ToString()),
            };
            var token = new JwtSecurityToken(
                issuer: _jwtSettings.Issuer,
                audience: _jwtSettings.Audience,
                signingCredentials: cred,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(expiaryMinutes)
            );
            var refreshToken = await CreateRefreshTokenAsync(token.Id, userData.UserId);
            var accessToken = new JwtSecurityTokenHandler().WriteToken(token);
            var tokensResult = new TokenDto()
            {
                jwtToken = accessToken,
                refreshToken = refreshToken,
            };
            return OperationResult<TokenDto>.SuccessResult(tokensResult);
        }

        public async Task<OperationResult<TokenDto>> ValidateAndRefreshToken(TokenDto reauestToken)
        {
            var jwtHandler = new JwtSecurityTokenHandler();
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Key));
            var validationParameters = new TokenValidationParameters()
            {
                ValidateIssuerSigningKey = true,
                ValidateIssuer = true,
                ValidateAudience = true,
                //ValidateLifetime = true,
                IssuerSigningKey = key,
                ValidIssuer = _jwtSettings.Issuer,
                ValidAudience = _jwtSettings.Audience,
                ClockSkew = TimeSpan.Zero,
            };
            // validating the jwt
            SecurityToken validatedToken;
            try
            {
                jwtHandler.ValidateToken(
                    reauestToken.jwtToken,
                    validationParameters,
                    out validatedToken
                );
            }
            catch
            {
                return OperationResult<TokenDto>.FailureResult(new[] { "invalid jwtToken" });
            }

            if (
                validatedToken is not JwtSecurityToken jwtToken
                || !jwtToken.SignatureAlgorithm.Equals(SecurityAlgorithms.HmacSha256)
            )
                return OperationResult<TokenDto>.FailureResult(new[] { "invalid jwtToken" });
            var tokenJti = jwtToken
                .Claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Jti)
                .Value;
            // just get one element but has to unwrapp it
            // validate refreshToken
            var storedRefreshToken = await _refrrshTokenRepo.GetFilterAsync(r =>
                r.Token == reauestToken.refreshToken
            );
            var refreshToken = storedRefreshToken.ToList().LastOrDefault();
            if (
                refreshToken is null
                || refreshToken.ExpiryDate < DateTime.UtcNow
                || refreshToken.Revoked
                || refreshToken.Used
                || refreshToken.JwtTokenId != tokenJti
            )
                return OperationResult<TokenDto>.FailureResult(new[] { "invalid Refresh Token" });
            // generate new token
            var userSub = jwtToken
                .Claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Sub)
                .Value;
            int.TryParse(userSub, out int userId);
            var user = await  _userRepo.GetByIdAsync(userId);
            var userEmail = user.Email;
            var userName = user.UserName;
            var StripeCostumerId = user.StripeUserId;
            var userRole = user.Role.ToString();
            if (userSub is null || userEmail is null || userRole is null)
                return OperationResult<TokenDto>.FailureResult(new[] { "invalid User Data" });
            refreshToken.Used = true;
            await _refrrshTokenRepo.UpdateAsync(refreshToken);
            var newToken = await GenerateToken(
                new LoginResultDto()
                {
                    email = userEmail,
                    UserName = userName,
                    role = userRole,
                    UserId = userId,
                    StripeCostumerId = StripeCostumerId,
                }
            );
            return OperationResult<TokenDto>.SuccessResult(newToken.Data);
        }

        private async Task<string> CreateRefreshTokenAsync(string jwtTokenId, int userID)
        {
            var refreshToken = new RefreshToken()
            {
                JwtTokenId = jwtTokenId,
                UserId = userID,
                CreationDate = DateTime.UtcNow,
                ExpiryDate = DateTime.UtcNow.AddDays(7),
            };
            var result = await _refrrshTokenRepo.AddAsync(refreshToken);
            return refreshToken.Token;
        }
    }
}
