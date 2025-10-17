using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.EntityFrameWork.Configurations
{
    public class RatingConfiguration : IEntityTypeConfiguration<Rating>
    {
        public void Configure(EntityTypeBuilder<Rating> builder)
        {
            builder.HasKey(ra => ra.Id);
            builder.Property(ra => ra.Rate).IsRequired();
            builder.ToTable(t =>
            {
                t.HasCheckConstraint("max_rating", "\"Rate\" >=1 AND \"Rate\" <= 5");
            });
            builder.Property(ra => ra.Comment).HasMaxLength(512);
            builder.Property(ra => ra.CreatedAt).HasColumnType("timestamptz");
            builder
                .HasOne(ra => ra.User)
                .WithMany(u => u.Ratings)
                .HasForeignKey(ra => ra.UserId);
            builder
                .HasOne(ra => ra.Recipe)
                .WithMany(re => re.ratings)
                .HasForeignKey(ra => ra.RecipeId);
        }
    }
}
