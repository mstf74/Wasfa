using Application.Dtos.Comment;
using Application.Dtos.Ingredient;
using Application.Dtos.Recipe;
using Application.Helpers;
using Application.Interfaces.Repositries;
using Application.Interfaces.Services;
using AutoMapper;
using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Application.Services
{
    public class RecipeService : IRecipeService
    {
        private readonly IRecipeRepo _recipeRepo;
        private readonly IGenericRepo<Rating> _ratingRepo;
        private readonly IMapper _mapper;

        public RecipeService(
            IRecipeRepo recipeRepo,
            IMapper mapper,
            IGenericRepo<Rating> ratingRepo
        )
        {
            _recipeRepo = recipeRepo;
            _mapper = mapper;
            _ratingRepo = ratingRepo;
        }

        public async Task<List<RecipeResponseDto>> GetAll()
        {
            var recipies = await _recipeRepo.GetFilterAsync(include: r => r.Include(r => r.ratings));
            var mappedRecipies = _mapper.Map<List<RecipeResponseDto>>(recipies);
            return mappedRecipies;
        }

        public async Task<PaginatedList<RecipeResponseDto>> GetFiltered(RecipeFilterRequest filters)
        {
            //iquerable
            if (
                filters.cookRate != CookRate.Quick
                && filters.cookRate != CookRate.Medium
                && filters.cookRate != CookRate.Long
                && filters.cookRate != CookRate.HighRate
            )
                filters.cookRate = default;
            var recipes = await FilterByRate(filters.cookRate);
            if (filters.name is not null)
                recipes = await FilterByName(filters.name);
            if (filters.ingredientsIds is not null && filters.ingredientsIds.Count > 0)
                recipes = await FilterByIngredients(filters.ingredientsIds);
            var recipeList = PaginatedList<Recipe>.Create(
                recipes,
                filters.pageIndex,
                filters.PageSize
            );
            var recipesResponse = _mapper.Map<PaginatedList<RecipeResponseDto>>(recipeList);
            return recipesResponse;
        }

        public async Task<OperationResult<RecipeFullDataDto>> GetById(int id)
        {
            var recipe = await _recipeRepo.GetRecipeFullData(id);
            if(recipe is null)
                return OperationResult<RecipeFullDataDto>.FailureResult(new[] {"no recipe found"});
            var mappedRecipe = new RecipeFullDataDto()
            {
                Id = recipe.Id,
                Name = recipe.Name,
                Description = recipe.Description,
                CookTime = recipe.CookTime,
                Image = recipe.image,
                Ingredients = _mapper.Map<List<RecipeIngredientDto>>(recipe.Ingerdients),
                Ratings = _mapper.Map<List<RatingDto>>(recipe.ratings),
                Comments = _mapper.Map<List<CommentResponseDto>>(recipe.comments)
            };
            return OperationResult<RecipeFullDataDto>.SuccessResult(mappedRecipe);
        }
        public async Task<OperationResult<RecipeResponseDto>> Add(
            RecipeRequestDto recipeDto,
            string filepath
        )
        {
            var recipe = _mapper.Map<Recipe>(recipeDto);
            recipe.image = filepath;
            var ingredients = _mapper.Map<List<RecipeIngerdient>>(recipeDto.Ingredients);
            recipe.Ingerdients = ingredients;
            var result = await _recipeRepo.AddAsync(recipe);
            if (!result)
                return OperationResult<RecipeResponseDto>.FailureResult(
                    new[] { "couldn't add the recipe" }
                );
            return OperationResult<RecipeResponseDto>.SuccessResult();
        }

        public async Task<OperationResult<RatingDto>> Rate(
            RatingDto ratingData,
            int userId
        )
        {
            // validated using fluent validation
            var query = await _ratingRepo.GetFilterAsync(r =>
                r.UserId == userId && r.RecipeId == ratingData.RecipeId
            );
            var existed = query.FirstOrDefault();
            if (existed is not null)
                return await UpdateRating(existed, ratingData);
            var rating = _mapper.Map<Rating>(ratingData);
            rating.UserId = userId;
            var result = await _ratingRepo.AddAsync(rating);
            if (!result)
                return OperationResult<RatingDto>.FailureResult(new[] { " failed to add" });
            return OperationResult<RatingDto>.SuccessResult();
        }

        private async Task<OperationResult<RatingDto>> UpdateRating(Rating existedRating, RatingDto ratingData)
        {
            existedRating.Comment = ratingData.Comment;
            existedRating.Rate = ratingData.Rate;
            var result = await _ratingRepo.UpdateAsync(existedRating);
            if (!result)
                return OperationResult<RatingDto>.FailureResult(
                    new[] { " failed to update" }
                );
            return OperationResult<RatingDto>.SuccessResult();
        }

        private async Task<IQueryable<Recipe>> FilterByRate(CookRate cookRate = default)
        {
            var recipes = await _recipeRepo.GetFilterAsync(include: r=> r.Include(r=> r.ratings));
            if (cookRate == default)
                return recipes;
            else if (cookRate == CookRate.Quick)
                return recipes.Where(r => r.CookTime <= 30);
            else if (cookRate == CookRate.Medium)
                return recipes.Where(r => r.CookTime <= 60 && r.CookTime > 30);
            else if (cookRate == CookRate.Long)
                return recipes.Where(r => r.CookTime >= 60 && r.CookTime < 60 * 4);
            else
                return recipes.Where(r => r.CookTime >= 60 * 4);
        }

        private async Task<IQueryable<Recipe>> FilterByName(string name) =>
            await _recipeRepo.GetFilterAsync(filter: r => r.Name.Contains(name));

        private async Task<IQueryable<Recipe>> FilterByIngredients(List<int> ingredientsIds) =>
            await _recipeRepo.GetFilterAsync(filter: r =>
                r.Ingerdients.Any(i => ingredientsIds.Contains(i.IngredientId))
            );
    }
}
