using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.EntityFrameWork
{
    public class AppDbContext : IdentityDbContext<ApplicationUser, IdentityRole<int>, int>
    {
        public AppDbContext(DbContextOptions options)
            : base(options) { }

        public DbSet<ApplicationUser> Users { get; set; }
        public DbSet<Ingredient> Ingredients { get; set; }
        public DbSet<Plan> Plans { get; set; }
        public DbSet<Recipe> Recipes { get; set; }
        public DbSet<Rating> Ratings { get; set; }
        public DbSet<RecipeIngerdient> RecipeIngerdients { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }
        public DbSet<Subscrption> Subscrptions { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }
    }
}
