using Application.Dtos.Ingredient;
using Application.Interfaces.Repositries;
using Domain.Entities;
using FluentValidation;

namespace Application.Validators.recipes
{
    public class RecipeIngredientsDtoValidator : AbstractValidator<RecipeIngredientDto>
    {
        private readonly IGenericRepo<Ingredient> _repo;

        public RecipeIngredientsDtoValidator(IGenericRepo<Ingredient> repo)
        {
            _repo = repo;
            RuleFor(r => r.quantity)
                .NotEmpty()
                .PrecisionScale(18, 2, true)
                .InclusiveBetween(1, 2000);
            RuleFor(r => r.Unit).NotEmpty().IsInEnum().WithMessage("invalid Unit");
            RuleFor(r => r.IngredientId)
                .MustAsync(IsExisted)
                .WithErrorCode("wrong id")
                .WithMessage("ingredient doesn't exist");
        }

        public async Task<bool> IsExisted(int id, CancellationToken token) =>
            await _repo.GetByIdAsync(id) is not null;
    }
}
