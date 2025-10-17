using Domain.Entities;

namespace Application.Interfaces.Repositries
{
    public interface IRecipeRepo:IGenericRepo<Recipe>
    {
        Recipe GetRecipeFullData(int id);
    }
}
