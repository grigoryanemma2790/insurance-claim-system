using InsuranceClaimManagementSystem.Domain.Entities;

namespace InsuranceClaimManagementSystem.Application.Interfaces.Repositories
{
    public interface IPolicyRepository
    {
        Task<Policy?> GetByIdAsync(int id);

        IQueryable<Policy> Query();

        Task AddAsync(Policy policy);

        Task SaveChangesAsync();
    }
}
