using InsuranceClaimManagementSystem.Application.DTOs.Claims;
using InsuranceClaimManagementSystem.Domain.Entities;

namespace InsuranceClaimManagementSystem.Application.Extensions
{
    public static class QueryableExtensions
    {
        public static IQueryable<Claim> ApplySorting(
            this IQueryable<Claim> query,
            string? sortBy,
            string? sortDirection)
        {
            if (string.IsNullOrWhiteSpace(sortBy))
            {
                return query.OrderByDescending(c => c.CreatedAt);
            }

            var isDesc = sortDirection?.ToLower() == "desc";

            return sortBy.ToLower() switch
            {
                "amount" => isDesc
                    ? query.OrderByDescending(c => c.Amount)
                    : query.OrderBy(c => c.Amount),

                "date" => isDesc
                    ? query.OrderByDescending(c => c.IncidentDate)
                    : query.OrderBy(c => c.IncidentDate),

                "createdat" => isDesc
                    ? query.OrderByDescending(c => c.CreatedAt)
                    : query.OrderBy(c => c.CreatedAt),

                "incidentdate" => isDesc
                ? query.OrderByDescending(c => c.IncidentDate)
                : query.OrderBy(c => c.IncidentDate),


                "status" => isDesc
                    ? query.OrderByDescending(c => c.Status)
                    : query.OrderBy(c => c.Status),

                "policynumber" => isDesc
                    ? query.OrderByDescending(c => c.Policy.PolicyNumber)
                    : query.OrderBy(c => c.Policy.PolicyNumber),


                _ => query.OrderByDescending(c => c.CreatedAt)
            };
        }

        public static IQueryable<Claim> ApplyFilter(
        this IQueryable<Claim> query,
        ClaimFilterDto filter)
        {
            if (filter == null)
            {
                return query;
            }
                
            if (filter.Status.HasValue)
            {
                query = query.Where(c => c.Status == filter.Status.Value);
            }

            if (filter.FromDate.HasValue)
            {
                query = query.Where(c => c.IncidentDate >= filter.FromDate.Value);
            }

            if (filter.ToDate.HasValue)
            {
                query = query.Where(c => c.IncidentDate <= filter.ToDate.Value);
            }

            if (filter.CreatedFrom.HasValue)
            {
                query = query.Where(c => c.CreatedAt >= filter.CreatedFrom);
            }
                
            if (filter.CreatedTo.HasValue)
            {
                query = query.Where(c => c.CreatedAt <= filter.CreatedTo);
            }            

            if (filter.MinAmount.HasValue)
            {
                query = query.Where(c => c.Amount >= filter.MinAmount.Value);
            }

            if (filter.MaxAmount.HasValue)
            {
                query = query.Where(c => c.Amount <= filter.MaxAmount.Value);
            }

            if (filter.PolicyId.HasValue)
            {
                query = query.Where(c => c.PolicyId == filter.PolicyId.Value);
            }

            return query;
        }
    }
}
