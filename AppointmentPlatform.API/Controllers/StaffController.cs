using AppointmentPlatform.API.DTOs.Staff.Requests;
using AppointmentPlatform.API.Helpers;
using AppointmentPlatform.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AppointmentPlatform.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = Roles.Owner)]
    public class StaffController : ControllerBase
    {
        private readonly IStaffService _staffService;

        public StaffController(IStaffService staffService)
        {
            _staffService = staffService;
        }

        private long GetOrganizationId()
        {
            var organizationId = User.FindFirst("OrganizationId")?.Value;

            if (string.IsNullOrWhiteSpace(organizationId))
                throw new UnauthorizedAccessException("Organization not found in token.");

            return long.Parse(organizationId);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateStaffRequest request)
        {
            var result = await _staffService.CreateStaffAsync(
                GetOrganizationId(),
                request);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _staffService.GetAllStaffAsync(
                GetOrganizationId());

            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(long id)
        {
            var result = await _staffService.GetStaffByIdAsync(
                GetOrganizationId(),
                id);

            if (!result.Success)
                return NotFound(result);

            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(
            long id,
            UpdateStaffRequest request)
        {
            var result = await _staffService.UpdateStaffAsync(
                GetOrganizationId(),
                id,
                request);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            var result = await _staffService.DeleteStaffAsync(
                GetOrganizationId(),
                id);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }
    }
}