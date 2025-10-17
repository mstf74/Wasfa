using Domain.Enums;

namespace Domain.Entities
{
    public class RecipeIngerdient
    {
        public int RecipeId { get; set; }
        public int IngredientId { get; set; }
        public decimal quantity { get; set; }
        public Units Unit { get; set; }
        public virtual Recipe Recipe { get; set; }
        public virtual Ingredient Ingredient { get; set; }
    }
}
