using Application.Dtos.Ingredient;

namespace Application.Dtos.Recipe
{
    public class RecipeRequestDto
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public int CookTime { get; set; }
        public List<RecipeIngredientDto> Ingredients {  get; set; }
    }
}
