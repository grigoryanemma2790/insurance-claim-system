namespace InsuranceClaimManagementSystem.Application.DTOs.Common
{
    public class SortingDto
    {
        public string? SortBy { get; set; }

        public string SortDirection { get; set; } = "desc";
    }
}
