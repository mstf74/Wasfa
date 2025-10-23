namespace Application.Dtos.Recipe
{
    public class RatingDto
    {
        public int RecipeId { get; set; }
        public byte Rate { get; set; }
        public string? Comment { get; set; }
    }
}
