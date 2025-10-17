using Domain.Enums;

namespace Domain.Entities
{
    public class Recipe
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int CookTime { get; set; }
        public string image { get; set; }
        public DateTime Created_at { get; set; }
        public DateTime? Updated_at { get; set; }
        public CookRate CookRate {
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
        public virtual ICollection<RecipeIngerdient> Ingerdients { get; set; } =
            new List<RecipeIngerdient>();
        public virtual ICollection<Rating> ratings { get; set; } = new List<Rating>();
        public virtual ICollection<Comment> comments { get; set; } = new List<Comment>();
    }
}
