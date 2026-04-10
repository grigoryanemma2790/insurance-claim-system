namespace InsuranceClaimManagementSystem.Application.Common
{
    using System.ComponentModel.DataAnnotations;

    public class JwtSettings
    {
        [Required]
        public string Key { get; set; } = default!;

        [Required]
        public string Issuer { get; set; } = default!;

        [Required]
        public string Audience { get; set; } = default!;

        [Range(1, int.MaxValue)]
        public int ExpiresInMinutes { get; set; }
        public int RefreshTokenDays { get; set; }
    }
}
