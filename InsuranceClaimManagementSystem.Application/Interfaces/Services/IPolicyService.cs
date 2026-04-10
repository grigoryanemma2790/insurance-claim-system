using InsuranceClaimManagementSystem.Application.DTOs.Policies;

namespace InsuranceClaimManagementSystem.Application.Interfaces.Services
{
    public interface IPolicyService
    {
        Task CreateAsync(CreatePolicyDto dto);

        Task<List<PolicyResponseDto>> GetUserPoliciesAsync();

        Task<List<PolicyResponseDto>> GetActivePoliciesAsync();
    }
}
