using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.EntityFrameWork.Configurations
{
    public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
    {
        public void Configure(EntityTypeBuilder<RefreshToken> builder)
        {
            builder.HasKey(r => r.Id);
            builder.Property(r => r.Token).IsRequired();
            builder.Property(r => r.JwtTokenId).IsRequired();
            builder.Property(r => r.Revoked).IsRequired().HasDefaultValue(false);
            builder.Property(r => r.Used).IsRequired().HasDefaultValue(false);
            builder.Property(r => r.CreationDate).IsRequired().HasColumnType("timestamptz");
            builder.Property(r => r.ExpiryDate).IsRequired().HasColumnType("timestamptz");
            builder
                .HasOne(r => r.User)
                .WithMany(u => u.RefreshTokens)
                .HasForeignKey(r => r.UserId);
        }
    }
}
