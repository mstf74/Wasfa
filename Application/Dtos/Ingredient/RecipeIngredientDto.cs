using Domain.Enums;

namespace Application.Dtos.Ingredient
{
    public class RecipeIngredientDto
    {
        public int IngredientId { get; set; }
        public string Name { get; set; }
        public decimal Quantity { get; set; }
        public Units? Unit { get; set; }
        public string DisplayText => $"{Quantity} {Unit} of {Name}";

    }
}
