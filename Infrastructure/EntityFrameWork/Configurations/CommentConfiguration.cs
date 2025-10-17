using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.EntityFrameWork.Configurations
{
    public class CommentConfiguration : IEntityTypeConfiguration<Comment>
    {
        public void Configure(EntityTypeBuilder<Comment> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.CommentText).IsRequired().HasMaxLength(512);
            builder.Property(x => x.CreatedAt).HasColumnType("timestamptz");
            builder
                .HasOne(x => x.Recipe)
                .WithMany(r => r.comments)
                .HasForeignKey(x => x.RecipeId);
            builder
                .HasOne(x => x.User)
                .WithMany(u => u.Comments)
                .HasForeignKey(x => x.UserId);
        }
    }
}
