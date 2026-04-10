using InsuranceClaimManagementSystem.Domain.Enums;

namespace InsuranceClaimManagementSystem.Domain.Entities
{
    public class Claim
    {
        public int Id { get; set; }

        public DateTime IncidentDate { get; set; }

        public string Description { get; set; } = string.Empty;

        public decimal Amount { get; set; }

        public ClaimStatus Status { get; set; } = ClaimStatus.Created;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public int UserId { get; set; }

        public int PolicyId { get; set; }

        // Navigation properties
        public User User { get; set; } = null!;

        public Policy Policy { get; set; } = null!;
    }
}
