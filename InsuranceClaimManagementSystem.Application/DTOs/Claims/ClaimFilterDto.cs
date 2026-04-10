using InsuranceClaimManagementSystem.Domain.Enums;

namespace InsuranceClaimManagementSystem.Application.DTOs.Claims
{
    public class ClaimFilterDto
    {
        public ClaimStatus? Status { get; set; }

        public int? PolicyId { get; set; }

        public decimal? MinAmount { get; set; }
        public decimal? MaxAmount { get; set; }

        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }

        public DateTime? CreatedFrom { get; set; }
        public DateTime? CreatedTo { get; set; }
    }
}
