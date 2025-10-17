using Domain.Enums;
using System.Transactions;

namespace Application.Dtos.Recipe
{
    public class RecipeResponseDto : RecipeRequestDto
    {
        public int Id { get; set; }
        public string image { get; set; }
        public CookRate CookRate { get; set; }
        public decimal Rating {  get; set; }
    }
}
