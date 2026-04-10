using InsuranceClaimManagementSystem.Application.DTOs.Claims;
using InsuranceClaimManagementSystem.Application.DTOs.Common;
using InsuranceClaimManagementSystem.Domain.Enums;

namespace InsuranceClaimManagementSystem.Application.Interfaces.Services
{
    public interface IClaimService
    {
        Task CreateAsync(CreateClaimDto dto);

        Task<PagedResult<ClaimResponseDto>> GetAsync(ClaimFilterDto filter,
            PaginationDto pagination,
            SortingDto sorting,
            bool isEmployee);

        Task UpdateStatusAsync(int claimId, ClaimStatus status);
    }
}
