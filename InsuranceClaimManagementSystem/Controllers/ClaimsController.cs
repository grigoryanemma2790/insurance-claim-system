using InsuranceClaimManagementSystem.Application.DTOs.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using InsuranceClaimManagementSystem.Application.DTOs.Common;
using InsuranceClaimManagementSystem.Application.Interfaces.Services;

namespace InsuranceClaimManagementSystem.API.Controllers
{
    [ApiController]
    [Route("api/claims")]
    public class ClaimsController : ControllerBase
    {
        private readonly IClaimService _claimService;

        public ClaimsController(IClaimService claimService)
        {
            _claimService = claimService;
        }

        [Authorize(Roles = "User")]
        [HttpPost]
        public async Task<IActionResult> Create(CreateClaimDto dto)
        {
            await _claimService.CreateAsync(dto);

            return Ok();
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Get(
            [FromQuery] ClaimFilterDto filter,
            [FromQuery] PaginationDto pagination,
            [FromQuery] SortingDto sorting)
        {
            var isEmployee = User.IsInRole("Employee");

            var result = await _claimService.GetAsync(
                filter,
                pagination,
                sorting,
                isEmployee);

            return Ok(result);
        }

        [Authorize(Roles = "Employee")]
        [HttpPatch("{id}/status")]
        public async Task<IActionResult> UpdateStatus(int id, UpdateClaimStatusDto dto)
        {
            await _claimService.UpdateStatusAsync(id, dto.Status);

            return Ok(new { message = "Status updated successfully" });
        }
    }
}
