using System.Security.Principal;
using Application.Dtos.Ingredient;
using Application.Helpers;
using Application.Interfaces.Repositries;
using Application.Interfaces.Services;
using AutoMapper;
using Domain.Entities;

namespace Application.Services
{
    public class IngredientService : IIngredientService
    {
        private readonly IGenericRepo<Ingredient> _repo;
        private readonly IMapper _mapper;

        public IngredientService(IGenericRepo<Ingredient> repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<List<IngredientResponseDto>> GetAll()
        {
            var ingredients = await _repo.GetAllAsync();
            var mapped = _mapper.Map<List<IngredientResponseDto>>(ingredients.ToList());
            return mapped;
        }

        public async Task<OperationResult<string>> Add(string ingredientName)
        {
            if (ingredientName is null)
                return OperationResult<string>.FailureResult(new[] { "no available inredient" });
            var ingredient = new Ingredient { Name = ingredientName, CreatedAt = DateTime.UtcNow };
            var result = await _repo.AddAsync(ingredient);
            if (!result)
                return OperationResult<string>.FailureResult(new[] { "unable to add ingredient" });
            return OperationResult<string>.SuccessResult(ingredientName);
        }

        public async Task<OperationResult<string>> Update(int id, string ingredientName)
        {
            var ingredient = await _repo.GetByIdAsync(id);
            if (ingredient is null)
                return OperationResult<string>.FailureResult(new[] { "no ingredient found" });
            if (ingredientName is null)
                return OperationResult<string>.FailureResult(new[] { "not valid name" });
            ingredient.UpdatedAt = DateTime.UtcNow;
            var result = await _repo.UpdateAsync(ingredient);
            if (!result)
                return OperationResult<string>.FailureResult(
                    new[] { "unable to update ingredient" }
                );
            return OperationResult<string>.SuccessResult(ingredientName);
        }

        public async Task<OperationResult<string>> Delete(int id)
        {
            var ingredient = await _repo.GetByIdAsync(id);
            if (ingredient is null)
                return OperationResult<string>.FailureResult(new[] { "no ingredient found" });
            var result = await _repo.DeleteAsync(id);
            if (!result)
                return OperationResult<string>.FailureResult(
                    new[] { "unable to update ingredient" }
                );
            return OperationResult<string>.SuccessResult();
        }

    }
}
