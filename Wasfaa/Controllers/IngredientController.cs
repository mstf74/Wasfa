using Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Wasfa.Helpers;

namespace Wasfa.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class IngredientController : ControllerBase
    {
        private readonly IIngredientService _ingredientService;
        public IngredientController(IIngredientService ingredientService)
        {
            _ingredientService = ingredientService;

        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll()
        {
            var ingredients = await _ingredientService.GetAll();
            return Ok(ingredients);
        }

        [HttpPost("{name}")]
        public async Task<IActionResult> Add(string name)
        {
            var result = await _ingredientService.Add(name);
            if (!result.Success)
            {
                var validationErrors = CreateVaidationErrorDetails.Create(
                    " Ingredient",
                    result.Errors
                );
                return BadRequest(validationErrors);
            }
            return Created(Request.Path.ToString(), name);
        }

        [HttpPut("{id}/{newName}")]
        public async Task<IActionResult> Update(int id, string newName)
        {
            var result = await _ingredientService.Update(id, newName);
            if (!result.Success)
            {
                var validationErrors = CreateVaidationErrorDetails.Create(
                    " Ingredient",
                    result.Errors
                );
                return BadRequest(validationErrors);
            }
            return Ok();
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _ingredientService.Delete(id);
            if (!result.Success)
            {
                var validationErrors = CreateVaidationErrorDetails.Create(
                    " Ingredient",
                    result.Errors
                );
                return BadRequest(validationErrors);
            }
            return NoContent();
        }

    }
}
