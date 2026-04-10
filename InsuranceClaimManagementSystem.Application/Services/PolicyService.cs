using System.Net;
using System.Security.Claims;

using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

using InsuranceClaimManagementSystem.Application.DTOs.Policies;
using InsuranceClaimManagementSystem.Application.Exceptions;
using InsuranceClaimManagementSystem.Application.Interfaces.Repositories;
using InsuranceClaimManagementSystem.Application.Interfaces.Services;
using InsuranceClaimManagementSystem.Domain.Entities;

namespace InsuranceClaimManagementSystem.Application.Services
{
    public class PolicyService : IPolicyService
    {
        private readonly IPolicyRepository _policyRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public PolicyService(
            IPolicyRepository policyRepository,
            IHttpContextAccessor httpContextAccessor)
        {
            _policyRepository = policyRepository;
            _httpContextAccessor = httpContextAccessor;
        }

        private int GetUserId()
        {
            var user = _httpContextAccessor.HttpContext?.User;

            if (user == null || !user.Identity?.IsAuthenticated == true)
            {
                throw new AppException("User not authenticated", HttpStatusCode.Unauthorized);
            }

            var userIdClaim = user.FindFirst(ClaimTypes.NameIdentifier);

            if (userIdClaim == null)
            {
                throw new AppException("User ID claim not found", HttpStatusCode.Unauthorized);
            }

            return int.Parse(userIdClaim.Value);
        }

        public async Task CreateAsync(CreatePolicyDto dto)
        {
            var userId = GetUserId();

            if (dto.StartDate >= dto.EndDate)
                throw new AppException("Invalid policy dates", HttpStatusCode.BadRequest);

            if (dto.PaidAmount > dto.MaxCompensation)
                throw new AppException("Invalid amounts", HttpStatusCode.BadRequest);

            var policy = new Policy
            {
                PolicyNumber = dto.PolicyNumber,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                PaidAmount = dto.PaidAmount,
                MaxCompensation = dto.MaxCompensation,
                InsuredObject = dto.InsuredObject,
                Terms = dto.Terms,
                UserId = userId
            };

            await _policyRepository.AddAsync(policy);
            await _policyRepository.SaveChangesAsync();
        }

        public async Task<List<PolicyResponseDto>> GetUserPoliciesAsync()
        {
            var userId = GetUserId();

            var policies = await _policyRepository.Query()
                .Where(p => p.UserId == userId)
                .OrderByDescending(p => p.StartDate)
                .ToListAsync();

            return policies.Select(p => new PolicyResponseDto
            {
                Id = p.Id,
                PolicyNumber = p.PolicyNumber,
                StartDate = p.StartDate,
                EndDate = p.EndDate,
                PaidAmount = p.PaidAmount,
                MaxCompensation = p.MaxCompensation,
                InsuredObject = p.InsuredObject,
                IsActive = p.EndDate >= DateTime.UtcNow
            }).ToList();
        }

        public async Task<List<PolicyResponseDto>> GetActivePoliciesAsync()
        {
            var userId = GetUserId();

            var policies = await _policyRepository.Query()
                .Where(p => p.UserId == userId && p.EndDate >= DateTime.UtcNow)
                .OrderByDescending(p => p.StartDate)
                .ToListAsync();

            return policies.Select(p => new PolicyResponseDto
            {
                Id = p.Id,
                PolicyNumber = p.PolicyNumber,
                InsuredObject = p.InsuredObject,
                MaxCompensation = p.MaxCompensation,
                IsActive = true
            }).ToList();
        }
    }
}
