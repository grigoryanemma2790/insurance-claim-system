using Microsoft.EntityFrameworkCore;

using InsuranceClaimManagementSystem.Domain.Entities;
using InsuranceClaimManagementSystem.Infrastructure.Data;
using InsuranceClaimManagementSystem.Application.Interfaces.Repositories;

namespace InsuranceClaimManagementSystem.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;

        public UserRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task AddAsync(User user)
        {
            _context.Users.Add(user);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
