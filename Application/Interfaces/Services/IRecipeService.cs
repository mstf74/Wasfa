using Application.Dtos.Recipe;
using Application.Helpers;

namespace Application.Interfaces.Services
{
    public interface IRecipeService
    {
        public Task<List<RecipeResponseDto>> GetAll();
        public Task<PaginatedList<RecipeResponseDto>> GetFiltered(RecipeFilterRequest filters);
        public Task<OperationResult<RecipeResponseDto>> Add(
            RecipeRequestDto recipeDto,
            string filepath
        );
        public Task<OperationResult<RatingRequestDto>> Rate(
            RatingRequestDto ratingData,
            int userId
        );
    }
}
