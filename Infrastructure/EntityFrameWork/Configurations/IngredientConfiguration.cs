using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.EntityFrameWork.Configurations
{
    public class IngredientConfiguration : IEntityTypeConfiguration<Ingredient>
    {
        public void Configure(EntityTypeBuilder<Ingredient> builder)
        {
            builder.HasKey(i => i.Id);
            builder.Property(i => i.Name).IsRequired().HasMaxLength(50);
            builder.Property(i => i.CreatedAt).IsRequired().HasColumnType("timestamptz");
            builder.Property(i => i.UpdatedAt).HasColumnType("timestamptz");
            builder
                .HasMany(i => i.Recipes)
                .WithOne(r => r.Ingredient)
                .HasForeignKey(r => r.IngredientId);
        }
    }
}
