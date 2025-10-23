using Domain.Entities;

namespace Application.Interfaces.Repositries
{
    public interface IRecipeRepo:IGenericRepo<Recipe>
    {
        Task<Recipe> GetRecipeFullData(int id);
    }
}
