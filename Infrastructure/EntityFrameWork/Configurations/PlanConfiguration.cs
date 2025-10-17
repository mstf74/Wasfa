using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.EntityFrameWork.Configurations
{
    public class PlanConfiguration : IEntityTypeConfiguration<Plan>
    {
        public void Configure(EntityTypeBuilder<Plan> builder)
        {
            builder.HasKey(p => p.Id);
            builder.Property(p => p.Name).IsRequired().HasMaxLength(50);
            builder.Property(p => p.Description).IsRequired().HasMaxLength(512);
            builder.Property(p => p.StripeProductId).IsRequired();
            builder.Property(p => p.Amount).IsRequired().HasPrecision(18,2);
            builder.Property(p => p.Currency).IsRequired();
            builder.Property(p => p.Interval).IsRequired().HasConversion<string>();
            builder.Property(p => p.IsActive).IsRequired();
        }
    }
}
