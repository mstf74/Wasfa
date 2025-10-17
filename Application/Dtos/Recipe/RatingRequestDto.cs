namespace Application.Dtos.Recipe
{
    public class RatingRequestDto
    {
        public int RecipeId { get; set; }
        public byte Rate { get; set; }
        public string? Comment { get; set; }
    }
}
