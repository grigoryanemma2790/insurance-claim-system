using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using InsuranceClaimManagementSystem.Domain.Entities;

namespace InsuranceClaimManagementSystem.Infrastructure.Configurations
{
    public class ClaimConfiguration : IEntityTypeConfiguration<Claim>
    {
        public void Configure(EntityTypeBuilder<Claim> builder)
        {
            builder.HasKey(c => c.Id);

            builder.Property(c => c.Amount)
                .HasPrecision(18, 2);

            builder.Property(c => c.Status)
                .IsRequired();

            builder.Property(c => c.Description)
                .IsRequired()
                .HasMaxLength(1000);

            builder.Property(c => c.IncidentDate)
                .IsRequired();

            builder.Property(c => c.CreatedAt)
                .IsRequired();

            builder.Property(c => c.UserId)
                .IsRequired();

            builder.Property(c => c.PolicyId)
                .IsRequired();

            builder.HasOne(c => c.User)
                .WithMany(u => u.Claims)
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(c => c.Policy)
                .WithMany(p => p.Claims)
                .HasForeignKey(c => c.PolicyId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(c => c.UserId);
            builder.HasIndex(c => c.Status);
            builder.HasIndex(c => c.CreatedAt);
        }
    }
}
