using Application.Dtos.Comment;
using Application.Dtos.Ingredient;
using Domain.Enums;

namespace Application.Dtos.Recipe
{
    public class RecipeFullDataDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int CookTime { get; set; }
        public string Image { get; set; }
        public decimal Rating => (decimal)Ratings.Average(r => r.Rate);

        public CookRate CookRate
        {
            get
            {
                if (CookTime <= 30)
                    return CookRate.Quick;
                if (CookTime <= 60)
                    return CookRate.Medium;
                if (CookTime > 60 * 4)
                    return CookRate.HighRate;
                return CookRate.Long;
            }
        }
        public List<RecipeIngredientDto> Ingredients { get; set; }
        public List<RatingDto> Ratings { get; set; }
        public List<CommentResponseDto> Comments { get; set; }
    }
}
