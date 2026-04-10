using Microsoft.EntityFrameworkCore;

using InsuranceClaimManagementSystem.Application.Interfaces.Repositories;
using InsuranceClaimManagementSystem.Domain.Entities;
using InsuranceClaimManagementSystem.Infrastructure.Data;

namespace InsuranceClaimManagementSystem.Infrastructure.Repositories
{
    public class PolicyRepository : IPolicyRepository
    {
        private readonly AppDbContext _context;

        public PolicyRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Policy?> GetByIdAsync(int id)
        {
            return await _context.Policies
                .Include(p => p.User)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public IQueryable<Policy> Query()
        {
            return _context.Policies
                .Include(p => p.User)
                .AsQueryable();
        }

        public async Task AddAsync(Policy policy)
        {
            await _context.Policies.AddAsync(policy);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
