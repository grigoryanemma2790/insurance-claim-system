using System.Net;
using System.Security.Claims;

using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

using InsuranceClaimManagementSystem.Application.DTOs.Claims;
using InsuranceClaimManagementSystem.Application.DTOs.Common;
using InsuranceClaimManagementSystem.Application.Exceptions;
using InsuranceClaimManagementSystem.Application.Extensions;
using InsuranceClaimManagementSystem.Application.Interfaces.Repositories;
using InsuranceClaimManagementSystem.Application.Interfaces.Services;
using InsuranceClaimManagementSystem.Domain.Enums;
using Claim = InsuranceClaimManagementSystem.Domain.Entities.Claim;

namespace InsuranceClaimManagementSystem.Application.Services
{
    public class ClaimService : IClaimService
    {
        private readonly IClaimRepository _claimRepository;
        private readonly IPolicyRepository _policyRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ClaimService(
            IClaimRepository claimRepository,
            IPolicyRepository policyRepository,
            IHttpContextAccessor httpContextAccessor)
        {
            _claimRepository = claimRepository;
            _policyRepository = policyRepository;
            _httpContextAccessor = httpContextAccessor;
        }

        private int GetCurrentUserId()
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

    public async Task CreateAsync(CreateClaimDto dto)
        {
            var userId = GetCurrentUserId();
            var policy = await _policyRepository.GetByIdAsync(dto.PolicyId);

            if (policy == null)
            {
                throw new AppException("Policy not found", HttpStatusCode.NotFound);
            }
                
            if (policy.UserId != userId)
            {
                throw new AppException("Unauthorized policy access", HttpStatusCode.Forbidden);
            }
                
            if (dto.Amount > policy.MaxCompensation)
            {
                throw new AppException("Amount exceeds policy limit", HttpStatusCode.BadRequest);
            }
                
            var claim = new Claim
            {
                IncidentDate = dto.IncidentDate,
                Description = dto.Description,
                Amount = dto.Amount,
                PolicyId = dto.PolicyId,
                UserId = userId,
                Status = ClaimStatus.Created
            };

            await _claimRepository.AddAsync(claim);
            await _claimRepository.SaveChangesAsync();
        }

        public async Task<PagedResult<ClaimResponseDto>> GetAsync(
            ClaimFilterDto filter,
            PaginationDto pagination,
            SortingDto sorting,
            bool isEmployee)
        {
            var userId = GetCurrentUserId();

            var query = _claimRepository.Query();

            if (!isEmployee)
            {
                query = query.Where(c => c.UserId == userId);
            }

            query = query.ApplyFilter(filter);

            query = query.ApplySorting(sorting.SortBy, sorting.SortDirection);

            var totalCount = await query.CountAsync();

            var items = await query
                .Skip((pagination.Page - 1) * pagination.PageSize)
                .Take(pagination.PageSize)
                .ToListAsync();

            return new PagedResult<ClaimResponseDto>
            {
                TotalCount = totalCount,
                Page = pagination.Page,
                PageSize = pagination.PageSize,
                Items = items.Select(c => new ClaimResponseDto
                {
                    Id = c.Id,
                    Description = c.Description,
                    Amount = c.Amount,
                    Status = c.Status.ToString(),
                    IncidentDate = c.IncidentDate,
                    CreatedAt = c.CreatedAt,
                    PolicyNumber = c.Policy.PolicyNumber
                }).ToList()
            };
        }

        public async Task UpdateStatusAsync(int id, ClaimStatus status)
        {
            if (!Enum.IsDefined(typeof(ClaimStatus), status))
            {
                throw new AppException("Invalid status", HttpStatusCode.BadRequest);
            }

            var claim = await _claimRepository.GetByIdAsync(id);

            if (claim == null)
            {
                throw new AppException("Claim not found", HttpStatusCode.NotFound);
            }


            if (claim.Status != ClaimStatus.Created)
            {
                throw new AppException("Claim already finalized", HttpStatusCode.BadRequest);
            }

            if (status != ClaimStatus.Approved && status != ClaimStatus.Rejected)
            {
                throw new AppException("Invalid status transition", HttpStatusCode.BadRequest);
            }

            claim.Status = status;

            await _claimRepository.SaveChangesAsync();
        }
    }
}
