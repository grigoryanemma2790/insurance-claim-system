using System;
using System.Collections.Generic;
using System.Text;

namespace InsuranceClaimManagementSystem.Application.DTOs.Auth
{
    public class RegisterDto
    {
        public required string Name { get; set; }

        public required string Email { get; set; }

        public required string Password { get; set; }
    }
}
