using Microsoft.EntityFrameworkCore;

using InsuranceClaimManagementSystem.Application.Interfaces.Repositories;
using InsuranceClaimManagementSystem.Domain.Entities;
using InsuranceClaimManagementSystem.Infrastructure.Data;

namespace InsuranceClaimManagementSystem.Infrastructure.Repositories
{
    public class ClaimRepository : IClaimRepository
    {
        private readonly AppDbContext _context;

        public ClaimRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Claim claim)
        {
            await _context.Claims.AddAsync(claim);
        }

        public async Task<Claim?> GetByIdAsync(int id)
        {
            return await _context.Claims
                .Include(c => c.Policy)
                .Include(c => c.User)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public IQueryable<Claim> Query()
        {
            return _context.Claims
                .Include(c => c.Policy)
                .AsNoTracking();
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
