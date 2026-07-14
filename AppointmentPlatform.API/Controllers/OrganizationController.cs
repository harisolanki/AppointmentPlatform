using AppointmentPlatform.API.DTOs.Organization.Requests;
using AppointmentPlatform.API.Helpers;
using AppointmentPlatform.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AppointmentPlatform.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = Roles.Owner)]
    public class OrganizationController : ControllerBase
    {
        private readonly IOrganizationService _organizationService;

        public OrganizationController(IOrganizationService organizationService)
        {
            _organizationService = organizationService;
        }

        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            var organizationIdClaim = User.FindFirst("OrganizationId")?.Value;

            if (string.IsNullOrEmpty(organizationIdClaim))
                return Unauthorized();

            var organizationId = long.Parse(organizationIdClaim);

            var result = await _organizationService.GetOrganizationAsync(organizationId);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpPut("profile")]
        public async Task<IActionResult> UpdateProfile(
            [FromBody] UpdateOrganizationRequest request)
        {
            var organizationIdClaim = User.FindFirst("OrganizationId")?.Value;

            if (string.IsNullOrEmpty(organizationIdClaim))
                return Unauthorized();

            var organizationId = long.Parse(organizationIdClaim);

            var result = await _organizationService.UpdateOrganizationAsync(
                organizationId,
                request);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }
    }
}