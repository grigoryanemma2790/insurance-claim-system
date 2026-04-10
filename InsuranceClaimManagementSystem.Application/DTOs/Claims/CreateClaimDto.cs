namespace InsuranceClaimManagementSystem.Application.DTOs.Claims
{
    public class CreateClaimDto
    {
        public DateTime IncidentDate { get; set; }
        public string Description { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public int PolicyId { get; set; }
    }
}
