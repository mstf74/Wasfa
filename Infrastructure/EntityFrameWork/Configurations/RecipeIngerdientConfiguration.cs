using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.EntityFrameWork.Configurations
{
    public class RecipeIngerdientConfiguration : IEntityTypeConfiguration<RecipeIngerdient>
    {
        public void Configure(EntityTypeBuilder<RecipeIngerdient> builder)
        {
            builder.HasKey(i => new { i.RecipeId, i.IngredientId });
            builder.Property(i => i.quantity).IsRequired().HasPrecision(18,2);
            builder.ToTable(t =>
            {
                t.HasCheckConstraint("ck_quantity", "\"quantity\" >= 1 AND \"quantity\" <= 2000");
            });
            builder.Property(i => i.Unit).IsRequired().HasConversion<string>();
            builder
                .HasOne(i => i.Recipe)
                .WithMany(r => r.Ingerdients)
                .HasForeignKey(i => i.RecipeId);
            builder
                .HasOne(i => i.Ingredient)
                .WithMany(r => r.Recipes)
                .HasForeignKey(i => i.IngredientId);
        }
    }
}
