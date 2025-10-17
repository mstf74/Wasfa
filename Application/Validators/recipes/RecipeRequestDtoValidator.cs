using Application.Dtos.Ingredient;
using Application.Dtos.Recipe;
using FluentValidation;

namespace Application.Validators.recipes
{
    public class RecipeRequestDtoValidator : AbstractValidator<RecipeRequestDto>
    {
        public RecipeRequestDtoValidator(RecipeIngredientsDtoValidator recipeIngredientValidator)
        {
            RuleFor(r => r.Name).MaximumLength(70).NotEmpty();
            RuleFor(r => r.Description).MaximumLength(512).NotEmpty();
            RuleFor(r => r.Ingredients)
                .Must(MinumumIngredients)
                .WithErrorCode("minimum")
                .WithMessage("the recipe must have at least 2 ingredients");
            RuleForEach(r => r.Ingredients)
                .SetValidator(recipeIngredientValidator);
        }

        public bool MinumumIngredients(List<RecipeIngredientDto> ingredients) =>
            ingredients.Count >= 2;
    }
}
