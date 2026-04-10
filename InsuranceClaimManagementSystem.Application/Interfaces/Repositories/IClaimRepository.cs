using InsuranceClaimManagementSystem.Domain.Entities;

namespace InsuranceClaimManagementSystem.Application.Interfaces.Repositories
{
    public interface IClaimRepository
    {
        Task AddAsync(Claim claim);

        Task<Claim?> GetByIdAsync(int id);

        IQueryable<Claim> Query();

        Task SaveChangesAsync();
    }
}
