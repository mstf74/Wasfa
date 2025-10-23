using System.Text.Json;
using System.Text.Json.Serialization;
using Application.Dtos.Recipe;
using Application.Interfaces.Services;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Wasfa.Helpers;

namespace Wasfa.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class recipeController : ControllerBase
    {
        private readonly IRecipeService _recipeService;
        private readonly IValidator<RecipeRequestDto> _recipeValidator;
        private readonly IValidator<RatingDto> _ratingValidator;

        public recipeController(
            IRecipeService recipeService,
            IValidator<RecipeRequestDto> recipeValidator,
            IValidator<RatingDto> ratingValidator
        )
        {
            _recipeService = recipeService;
            _recipeValidator = recipeValidator;
            _ratingValidator = ratingValidator;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll()
        {
            var recipes = await _recipeService.GetAll();
            return Ok(recipes);
        }

        [AllowAnonymous]
        [HttpGet("paginated")]
        public async Task<IActionResult> GetPaginated([FromQuery] RecipeFilterRequest filters)
        {
            var recipes = await _recipeService.GetFiltered(filters);
            return Ok(recipes);
        }

        [AllowAnonymous]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _recipeService.GetById(id);
            if (!result.Success)
            {
                var validationErrors = CreateVaidationErrorDetails.Create("Recipe", result.Errors);
                return BadRequest(validationErrors);
            }
            return Ok(result.Data);
        }

        [HttpPost]
        [Authorize(Roles ="Admin")]

        public async Task<IActionResult> Add([FromForm] FromData<string> recipe)
        {
            RecipeRequestDto reciopeDto;
            try
            {
                reciopeDto = JsonSerializer.Deserialize<RecipeRequestDto>(
                    recipe.data,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true,
                        Converters = { new JsonStringEnumConverter() },
                    }
                );
            }
            catch (JsonException ex)
            {
                return BadRequest($"invalid Json format : {ex.Message}");
            }
            var validationResult = await _recipeValidator.ValidateAsync(reciopeDto);
            if (!validationResult.IsValid)
            {
                var validationErrors = new HttpValidationProblemDetails(
                    validationResult.ToDictionary()
                );
                return BadRequest(validationErrors);
            }
            var baseUrl = $"{Request.Scheme}://{Request.Host}";
            var filePath = FileHandling.UploadFile(recipe.file, baseUrl);
            var result = await _recipeService.Add(reciopeDto, filePath);
            if (!result.Success)
            {
                var validationErrors = CreateVaidationErrorDetails.Create(" Recipe", result.Errors);
                return BadRequest(validationErrors);
            }
            return Created(Request.Path.ToString(), reciopeDto);
        }

        [HttpPost("Rate")]
        [Authorize]
        public async Task<IActionResult> Rate([FromQuery] RatingDto Rating)
        {
            var validationResult = await _ratingValidator.ValidateAsync(Rating);
            if (!validationResult.IsValid)
            {
                var validationErrors = new HttpValidationProblemDetails(
                    validationResult.ToDictionary()
                );
                return BadRequest(validationErrors);
            }
            var userId = UserClaims.GetUserId(User);
            var result = await _recipeService.Rate(Rating, userId);
            if (!result.Success)
            {
                var validationErrors = CreateVaidationErrorDetails.Create(" rating", result.Errors);
                return BadRequest(validationErrors);
            }
            return Created(Request.Path.ToString(), Rating);
        }
    }
}
