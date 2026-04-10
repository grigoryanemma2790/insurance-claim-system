namespace InsuranceClaimManagementSystem.Application.DTOs.Auth
{
    public class AuthResponseDto
    {
        public required string AccessToken { get; set; }
        public string? RefreshToken { get; set; }
        public UserDto? User { get; set; }
    }
}
