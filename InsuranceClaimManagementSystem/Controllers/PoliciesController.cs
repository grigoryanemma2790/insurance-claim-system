using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using InsuranceClaimManagementSystem.Application.DTOs.Policies;
using InsuranceClaimManagementSystem.Application.Interfaces.Services;

namespace InsuranceClaimManagementSystem.API.Controllers
{
    [ApiController]
    [Route("api/policies")]
    public class PoliciesController : ControllerBase
    {
        private readonly IPolicyService _policyService;

        public PoliciesController(IPolicyService policyService)
        {
            _policyService = policyService;
        }

        [Authorize(Roles = "User")]
        [HttpPost]
        public async Task<IActionResult> Create(CreatePolicyDto dto)
        {
            await _policyService.CreateAsync(dto);

            return Ok();
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetUserPolicies()
        {
            var result = await _policyService.GetUserPoliciesAsync();

            return Ok(result);
        }

        [Authorize]
        [HttpGet("active")]
        public async Task<IActionResult> GetActivePolicies()
        {
            var result = await _policyService.GetActivePoliciesAsync();

            return Ok(result);
        }
    }
}
