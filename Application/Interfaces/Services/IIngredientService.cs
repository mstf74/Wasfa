using Application.Dtos.Ingredient;
using Application.Helpers;

namespace Application.Interfaces.Services
{
    public interface IIngredientService
    {
        public Task<List<IngredientResponseDto>> GetAll();
        public Task<OperationResult<string>> Add(string ingredientName);
        public Task<OperationResult<string>> Update(int id, string ingredientName);
        public Task<OperationResult<string>> Delete(int id);
    }
}
