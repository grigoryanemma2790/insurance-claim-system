namespace InsuranceClaimManagementSystem.Application.DTOs.Policies
{
    public class PolicyResponseDto
    {
        public int Id { get; set; }
        public string PolicyNumber { get; set; } = string.Empty;

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public decimal PaidAmount { get; set; }
        public decimal MaxCompensation { get; set; }

        public string InsuredObject { get; set; } = string.Empty;

        public bool IsActive { get; set; }
    }
}
