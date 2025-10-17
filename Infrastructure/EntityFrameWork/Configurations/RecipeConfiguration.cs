using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.EntityFrameWork.Configurations
{
    public class RecipeConfiguration : IEntityTypeConfiguration<Recipe>
    {
        public void Configure(EntityTypeBuilder<Recipe> builder)
        {
            builder.HasKey(r => r.Id);
            builder.Property(r => r.Name).IsRequired().HasMaxLength(70);
            builder.Property(r => r.Description).IsRequired().HasMaxLength(512);
            builder.Property(r => r.image).IsRequired().HasMaxLength(512);
            builder.Property(r => r.Created_at).IsRequired().HasColumnType("timestamptz");
            builder.Property(r => r.Updated_at).HasColumnType("timestamptz");
            builder.Property(r => r.CookTime).IsRequired();
            builder.Ignore(r => r.CookRate);
            builder
                .HasMany(r => r.Ingerdients)
                .WithOne(i => i.Recipe)
                .HasForeignKey(i => i.RecipeId);
            builder
                .HasMany(r => r.ratings)
                .WithOne(ra => ra.Recipe)
                .HasForeignKey(ra => ra.RecipeId);
            builder
                .HasMany(r => r.comments)
                .WithOne(c => c.Recipe)
                .HasForeignKey(c => c.RecipeId);
        }
    }
}
