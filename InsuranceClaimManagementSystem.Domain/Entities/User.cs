using InsuranceClaimManagementSystem.Domain.Enums;

namespace InsuranceClaimManagementSystem.Domain.Entities
{
    public class User
    {
        public int Id { get; set; }

        public required string Name { get; set; }

        public required string Email { get; set; }

        public string PasswordHash { get; set; } = string.Empty;

        public required UserRole Role { get; set; }

        public bool IsDeleted { get; set; }

        // Navigation properties
        public List<Policy> Policies { get; set; } = new();

        public List<Claim> Claims { get; set; } = new();

        public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
    }
}
