namespace InsuranceClaimManagementSystem.Domain.Entities
{
    public class Policy
    {
        public int Id { get; set; }

        public string PolicyNumber { get; set; } = string.Empty;

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public decimal PaidAmount { get; set; }

        public decimal MaxCompensation { get; set; }

        public string InsuredObject { get; set; } = string.Empty;
        public string Terms { get; set; } = string.Empty;

        public int UserId { get; set; }

        // Navigation properties
        public User User { get; set; } = null!;

        public List<Claim> Claims { get; set; } = new();
    }
}
