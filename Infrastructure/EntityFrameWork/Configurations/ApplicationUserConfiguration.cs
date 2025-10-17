using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.EntityFrameWork.Configurations
{
    public class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
    {
        public void Configure(EntityTypeBuilder<ApplicationUser> builder)
        {
            builder.HasKey(a => a.Id);
            builder.HasIndex(a => a.UserName).IsUnique();
            builder.Property(a => a.Role).HasConversion<string>();
            builder.HasIndex(a => a.PhoneNumber).IsUnique();
            builder.Property(a => a.RegisterdAt).IsRequired().HasColumnType("timestamptz");
            builder
                .HasMany(a => a.Comments)
                .WithOne(c => c.User)
                .HasForeignKey(c => c.UserId);
            builder
                .HasMany(a => a.Ratings)
                .WithOne(r => r.User)
                .HasForeignKey(r => r.UserId);
        }
    }
}