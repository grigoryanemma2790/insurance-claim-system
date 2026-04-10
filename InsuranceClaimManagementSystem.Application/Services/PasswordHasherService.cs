using Microsoft.AspNetCore.Identity;

using InsuranceClaimManagementSystem.Domain.Entities;
using InsuranceClaimManagementSystem.Application.Interfaces.Infrastructure;

namespace InsuranceClaimManagementSystem.Application.Services
{
    public class PasswordHasherService : IPasswordHasherService
    {
        private readonly PasswordHasher<User> _hasher = new();

        public string HashPassword(User user, string password)
        {
            return _hasher.HashPassword(user, password);
        }

        public bool VerifyPassword(User user, string password)
        {
            return _hasher.VerifyHashedPassword(user, user.PasswordHash, password)
                   == PasswordVerificationResult.Success;
        }
    }
}
