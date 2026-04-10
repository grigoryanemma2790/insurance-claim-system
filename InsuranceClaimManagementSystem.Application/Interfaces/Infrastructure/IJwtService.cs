using InsuranceClaimManagementSystem.Domain.Entities;

namespace InsuranceClaimManagementSystem.Application.Interfaces.Infrastructure
{
    public interface IJwtService
    {
        string GenerateToken(User user);
        string GenerateRefreshToken();
    }
}
