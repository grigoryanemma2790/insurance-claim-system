using InsuranceClaimManagementSystem.Domain.Entities;

namespace InsuranceClaimManagementSystem.Application.Interfaces.Repositories
{
    public interface IRefreshTokenRepository
    {
        Task AddAsync(RefreshToken token);

        Task<RefreshToken?> GetByTokenAsync(string token);

        Task<List<RefreshToken>> GetByUserIdAsync(int userId);

        Task RevokeAsync(RefreshToken token);

        Task RevokeAllAsync(int userId);

        Task SaveChangesAsync();
    }
}
