using InsuranceClaimManagementSystem.Application.Common;
using InsuranceClaimManagementSystem.Application.DTOs.Auth;
using InsuranceClaimManagementSystem.Application.Exceptions;
using InsuranceClaimManagementSystem.Application.Interfaces.Infrastructure;
using InsuranceClaimManagementSystem.Application.Interfaces.Repositories;
using InsuranceClaimManagementSystem.Application.Interfaces.Services;
using InsuranceClaimManagementSystem.Domain.Entities;
using InsuranceClaimManagementSystem.Domain.Enums;
using Microsoft.Extensions.Options;
using System.Net;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IJwtService _jwtService;
    private readonly JwtSettings _jwtSettings;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IPasswordHasherService _passwordHasherService;

    public AuthService(
        IUserRepository userRepository,
        IJwtService jwtService,
        IPasswordHasherService passwordHasherService,
        IRefreshTokenRepository refreshTokenRepository,
        IOptions<JwtSettings> jwtSettings
        )
    {
        _userRepository = userRepository;
        _jwtService = jwtService;
        _passwordHasherService = passwordHasherService;
        _refreshTokenRepository = refreshTokenRepository;
        _jwtSettings = jwtSettings.Value;
    }

    #region Registrations
    public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto)
    {
        var existingUser = await _userRepository.GetByEmailAsync(dto.Email);

        if (existingUser != null)
        {
            throw new AppException("User already exists", HttpStatusCode.BadRequest);
        }
            
        var user = new User
        {
            Name = dto.Name,
            Email = dto.Email,
            Role = UserRole.User
        };

        user.PasswordHash = _passwordHasherService.HashPassword(user, dto.Password);

        await _userRepository.AddAsync(user);
        await _userRepository.SaveChangesAsync();

        var accessToken = _jwtService.GenerateToken(user);
        var refreshToken = CreateRefreshToken(user.Id);

        await _refreshTokenRepository.AddAsync(refreshToken);
        await _refreshTokenRepository.SaveChangesAsync();

        return new AuthResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken.Token,
            User = new UserDto { Email = user.Email, Role = user.Role.ToString(), Id = user.Id },
        };
    }

    #endregion Registrations

    #region Login
    public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
    {
        var user = await _userRepository.GetByEmailAsync(dto.Email);

        if (user == null || !_passwordHasherService.VerifyPassword(user, dto.Password))
        {
            throw new AppException("Invalid credentials", HttpStatusCode.Unauthorized);
        }
            
        var accessToken = _jwtService.GenerateToken(user);
        var refreshToken = CreateRefreshToken(user.Id);

        await _refreshTokenRepository.AddAsync(refreshToken);
        await _refreshTokenRepository.SaveChangesAsync();

        return new AuthResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken.Token,
            User = new UserDto { Email = user.Email, Role = user.Role.ToString(), Id = user.Id },
        };
    }

    #endregion Login

    #region Logout

    public async Task LogoutAsync(string refreshToken)
    {
        var refToken = await _refreshTokenRepository.GetByTokenAsync(refreshToken);

        if (refToken == null)
        {
            return;
        }
            
        await _refreshTokenRepository.RevokeAsync(refToken);
        await _refreshTokenRepository.SaveChangesAsync();
    }

    #endregion Logout

    #region RefreshTokens

    public async Task<AuthResponseDto> RefreshTokenAsync(string refreshToken)
    {
        var storedToken = await _refreshTokenRepository.GetByTokenAsync(refreshToken);

        if (storedToken == null || storedToken.IsRevoked || storedToken.IsExpired)
        {
            throw new AppException("Invalid refresh token", HttpStatusCode.Unauthorized);
        }        
            
        var user = storedToken.User!;

        await _refreshTokenRepository.RevokeAsync(storedToken);

        var newAccessToken = _jwtService.GenerateToken(user);

        var newRefreshToken = new RefreshToken
        {
            Token = _jwtService.GenerateRefreshToken(),
            ExpiryDate = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenDays),
            CreatedAt = DateTime.UtcNow,
            IsRevoked = false,
            UserId = user.Id
        };

        storedToken.ReplacedByToken = newRefreshToken.Token;

        await _refreshTokenRepository.AddAsync(newRefreshToken);
        await _refreshTokenRepository.SaveChangesAsync();

        return new AuthResponseDto
        {
            AccessToken = newAccessToken,
            RefreshToken = newRefreshToken.Token,
            User = new UserDto { Email = user.Email, Role = user.Role.ToString(), Id = user.Id },
        };
    }

    #endregion RefreshTokens

    private RefreshToken CreateRefreshToken(int userId)
    {
        return new RefreshToken
        {
            Token = _jwtService.GenerateRefreshToken(),
            ExpiryDate = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenDays),
            CreatedAt = DateTime.UtcNow,
            IsRevoked = false,
            RevokedAt = null,
            ReplacedByToken = null,
            UserId = userId
        };
    }
}