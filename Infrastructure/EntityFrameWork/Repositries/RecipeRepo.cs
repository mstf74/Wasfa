using Application.Interfaces.Repositries;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.EntityFrameWork.Repositries
{
    public class RecipeRepo : GenericRepo<Recipe>, IRecipeRepo
    {
        public RecipeRepo(AppDbContext dbContext)
            : base(dbContext) { }

        public async Task<Recipe> GetRecipeFullData(int id)
        {
            var recipe = await _dbset
                .Include(r => r.comments)
                    .ThenInclude(c => c.User)
                .Include(r => r.ratings)
                .Include(r => r.Ingerdients)
                    .ThenInclude(i => i.Ingredient)
                .AsSplitQuery()
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.Id == id);
            return recipe;
        }
    }
}
