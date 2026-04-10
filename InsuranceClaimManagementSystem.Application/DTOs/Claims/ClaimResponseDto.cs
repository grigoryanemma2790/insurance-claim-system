namespace InsuranceClaimManagementSystem.Application.DTOs.Claims
{
    public class ClaimResponseDto
    {
        public int Id { get; set; }
        public string? Description { get; set; }
        public DateTime IncidentDate { get; set; }
        public decimal Amount { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public string PolicyNumber { get; set; } = string.Empty;
    }
}
