using Application.Dtos;
using Application.Dtos.User;
using Application.Interfaces.Services;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration.UserSecrets;
using Wasfa.Helpers;

namespace Wasfa.ControllersConf
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IJwtService _jwtService;
        private readonly IValidator<RegistrationDto> _registrationvalidator;
        private readonly IValidator<LoginDto> _loginValidator;
        private readonly IValidator<UpdateUserRequestDto> _UpdatingValidator;

        public AccountController(
            IUserService userService,
            IJwtService jwtService,
            IValidator<RegistrationDto> registrationvalidator,
            IValidator<LoginDto> loginValidator,
            IValidator<UpdateUserRequestDto> updatingValidator
        )
        {
            _userService = userService;
            _jwtService = jwtService;
            _registrationvalidator = registrationvalidator;
            _loginValidator = loginValidator;
            _UpdatingValidator = updatingValidator;
        }

        [HttpPost("Register")]
        public async Task<IActionResult> Register(RegistrationDto user)
        {
            var validationResult = await _registrationvalidator.ValidateAsync(user);
            if (!validationResult.IsValid)
            {
                var validationErrors = new HttpValidationProblemDetails(
                    validationResult.ToDictionary()
                );
                return BadRequest(validationErrors);
            }
            var result = await _userService.Register(user);
            if (!result.Success)
            {
                var validationErrors = CreateVaidationErrorDetails.Create("Account", result.Errors);
                return BadRequest(validationErrors);
            }
            return Created(Request.Path.ToString(),user);
        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login(LoginDto userData)
        {
            var validationResult = await _loginValidator.ValidateAsync(userData);
            if (!validationResult.IsValid)
            {
                var validationErrors = new HttpValidationProblemDetails(
                    validationResult.ToDictionary()
                );
                return BadRequest(validationErrors);
            }
            var result = await _userService.Login(userData);
            if (!result.Success)
            {
                var validationErrors = CreateVaidationErrorDetails.Create("Account", result.Errors);
                return BadRequest(validationErrors);
            }

            var tokenResult = await _jwtService.GenerateToken(result.Data);
            SetRefreshTokenCookie(tokenResult.Data.refreshToken);
            return Ok(tokenResult.Data.jwtToken);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var user = await _userService.GetById(id);
            return Ok(user);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateUserRequestDto userDto)
        {
            var validationResult = _UpdatingValidator.Validate(userDto);
            if (!validationResult.IsValid)
            {
                var validationErrors = new HttpValidationProblemDetails(
                    validationResult.ToDictionary()
                );
                return BadRequest(validationErrors);
            }
            userDto.id = id;
            var result = await _userService.Update(userDto);
            if (!result.Success)
            {
                var validationErrors = CreateVaidationErrorDetails.Create("Account", result.Errors);
                return BadRequest(validationErrors);
            }
            return Ok(result);
        }

        [HttpPost("RefreshToken")]
        // reresh in cookies, search about it
        public async Task<IActionResult> RefreshToken(string jwtToken)
        {
            var refreshToken = Request.Cookies["RefreshToken"];
            var requestToken = new TokenDto() { jwtToken = jwtToken, refreshToken = refreshToken };
            var result = await _jwtService.ValidateAndRefreshToken(requestToken);
            if (!result.Success)
            {
                var validationErrors = CreateVaidationErrorDetails.Create("Account", result.Errors);
                return BadRequest(validationErrors);
            }
            SetRefreshTokenCookie(result.Data.refreshToken);
            return Ok(result.Data.jwtToken);
        }

        [HttpPost("Reset-password-request")]
        public async Task<IActionResult> SendResetPasswordMail(string email)
        {
            await _userService.SendResetPasswordMail(email);
            return Ok("email sent");
        }

        [HttpPost("Reset-password")]
        public async Task<IActionResult> ResetPassword(
            [FromQuery] int userId,
            [FromQuery] string token,
            [FromQuery] string newPassword
        )
        {
            var result = await _userService.ResetPassword(userId, token, newPassword);
            if (!result.Success)
            {
                var validationErrors = CreateVaidationErrorDetails.Create("Account", result.Errors);
                return BadRequest(validationErrors);
            }
            return Ok("Password reset Successfully");
        }

        [HttpPost("Confirm-email")]
        public async Task<IActionResult> ConfirmEmail(
            [FromQuery] int userId,
            [FromQuery] string token
        )
        {
            var result = await _userService.ConfirmEmail(userId, token);
            if (!result.Success)
            {
                var validationErrors = CreateVaidationErrorDetails.Create("Account", result.Errors);
                return BadRequest(validationErrors);
            }
            return Ok("your Email is confirmed");
        }

        private void SetRefreshTokenCookie(string refreshToken)
        {
            Response.Cookies.Append(
                "RefreshToken",
                refreshToken,
                new CookieOptions()
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Strict,
                    Expires = DateTime.UtcNow.AddDays(7),
                }
            );
        }
    }
}
