using InsuranceClaimManagementSystem.Domain.Entities;

namespace InsuranceClaimManagementSystem.Application.Interfaces.Infrastructure
{
    public interface IPasswordHasherService
    {
        string HashPassword(User user, string password);
        bool VerifyPassword(User user, string password);
    }
}
