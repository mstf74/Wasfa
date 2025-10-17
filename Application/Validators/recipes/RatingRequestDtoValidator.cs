using Application.Dtos.Recipe;
using Application.Interfaces.Repositries;
using Domain.Entities;
using FluentValidation;

namespace Application.Validators.recipes
{
    public class RatingRequestDtoValidator : AbstractValidator<RatingRequestDto>
    {
        private readonly IGenericRepo<Recipe> _recipeRepo;
        public RatingRequestDtoValidator(IGenericRepo<Recipe> recipeRepo)
        {
            _recipeRepo = recipeRepo;
            RuleFor(x => x.Rate).InclusiveBetween((byte)1,(byte) 5);
            RuleFor(x => x.RecipeId).MustAsync(ExistedRecipe);
            RuleFor(x => x.Comment).MaximumLength(512);

        }
        private async Task<bool> ExistedRecipe(int id, CancellationToken token)
        => await _recipeRepo.GetByIdAsync(id) is not null;

        
    }
}
