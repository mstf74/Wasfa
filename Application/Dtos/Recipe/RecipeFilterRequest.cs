using Domain.Enums;

namespace Application.Dtos.Recipe
{
    public class RecipeFilterRequest
    {
        public int pageIndex { get; set; }
        public int PageSize { get; set; }
        public CookRate cookRate { get; set; }
        public string? name { get; set; }
        public List<int>? ingredientsIds { get; set; }
    }
}
