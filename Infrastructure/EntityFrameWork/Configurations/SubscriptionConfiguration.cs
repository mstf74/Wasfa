using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.EntityFrameWork.Configurations
{
    public class SubscriptionConfiguration : IEntityTypeConfiguration<Subscrption>
    {
        public void Configure(EntityTypeBuilder<Subscrption> builder)
        {
            builder.HasKey(s => s.Id);
            builder.Property(s => s.StartDate).IsRequired().HasColumnType("timestamptz");
            builder.Property(s => s.EndDate).HasColumnType("timestamptz");
            builder.Property(s => s.IsActive).IsRequired().HasDefaultValue(true);
            builder.Property(s => s.StripeSubscriptionId).IsRequired();
            builder
                .Property(s => s.Status)
                .IsRequired()
                .HasConversion<string>()
                .HasDefaultValue(Status.Active);
            builder
                .HasOne(s => s.User)
                .WithMany(u => u.Subscrptions)
                .HasForeignKey(s => s.UserID);
            builder
                .HasOne(s => s.Plan)
                .WithMany(p => p.Subscrptions)
                .HasForeignKey(s => s.PlanId);
        }
    }
}
