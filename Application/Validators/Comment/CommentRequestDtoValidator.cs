using Application.Dtos.Comment;
using Application.Interfaces.Repositries;
using Domain.Entities;
using FluentValidation;

namespace Application.Validators.Comment
{
    public class CommentRequestDtoValidator : AbstractValidator<CommentRequestDto>
    {
        private readonly IGenericRepo<Recipe> _recipeRepo;

        public CommentRequestDtoValidator(IGenericRepo<Recipe> recipeRepo)
        {
            _recipeRepo = recipeRepo;
            RuleFor(c => c.RecipeId)
                .MustAsync(RecipeExist)
                .WithErrorCode("recipeExistance")
                .WithMessage("recipe does not exist");
            RuleFor(c => c.CommentText).NotEmpty().MaximumLength(512);
        }

        private async Task<bool> RecipeExist(int id, CancellationToken token) =>
            await _recipeRepo.GetByIdAsync(id) is not null;
    }
}
