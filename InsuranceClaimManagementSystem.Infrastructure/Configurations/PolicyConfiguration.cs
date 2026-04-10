using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using InsuranceClaimManagementSystem.Domain.Entities;

namespace InsuranceClaimManagementSystem.Infrastructure.Configurations
{
    public class PolicyConfiguration : IEntityTypeConfiguration<Policy>
    {
        public void Configure(EntityTypeBuilder<Policy> builder)
        {
            builder.HasKey(p => p.Id);

            builder.HasIndex(p => p.PolicyNumber)
                .IsUnique();

            builder.Property(p => p.PolicyNumber)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(p => p.PaidAmount)
                .HasPrecision(18, 2);

            builder.Property(p => p.MaxCompensation)
                .HasPrecision(18, 2);

            builder.Property(p => p.StartDate)
                .IsRequired();

            builder.Property(p => p.EndDate)
                .IsRequired();

            builder.Property(p => p.InsuredObject)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(p => p.Terms)
                .IsRequired()
                .HasMaxLength(500);

            builder.HasOne(p => p.User)
                .WithMany(u => u.Policies)
                .HasForeignKey(p => p.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(p => p.Claims)
                .WithOne(c => c.Policy)
                .HasForeignKey(c => c.PolicyId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasQueryFilter(p => !p.User.IsDeleted);
        }
    }
}
