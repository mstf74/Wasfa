using Domain.Enums;

namespace Application.Dtos.Ingredient
{
    public class RecipeIngredientDto
    {
        public int IngredientId { get; set; }
        public decimal quantity { get; set; }
        public Units? Unit { get; set; }
    }
}
