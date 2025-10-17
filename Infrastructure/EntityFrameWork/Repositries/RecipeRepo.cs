using Application.Interfaces.Repositries;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.EntityFrameWork.Repositries
{
    public class RecipeRepo : GenericRepo<Recipe>, IRecipeRepo
    {
        public RecipeRepo(AppDbContext dbContext)
            : base(dbContext) { }

        public Recipe GetRecipeFullData(int id)
        {
            var recipe = _dbset
                .Include(r => r.comments)
                .Include(r => r.ratings)
                .Include(r => r.Ingerdients)
                    .ThenInclude(i => i.Ingredient)
                .AsSingleQuery()
                .AsNoTracking()
                .FirstOrDefault(r => r.Id == id);
            return recipe;
        }
    }
}
