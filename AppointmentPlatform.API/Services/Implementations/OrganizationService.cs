using AppointmentPlatform.API.Data;
using AppointmentPlatform.API.DTOs.Common;
using AppointmentPlatform.API.DTOs.Organization.Requests;
using AppointmentPlatform.API.DTOs.Organization.Responses;
using AppointmentPlatform.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AppointmentPlatform.API.Services.Implementations
{
    public class OrganizationService : IOrganizationService
    {
        private readonly ApplicationDbContext _context;

        public OrganizationService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ApiResponse<OrganizationResponse>> GetOrganizationAsync(long organizationId)
        {
            var organization = await _context.Organizations
                .FirstOrDefaultAsync(x => x.Id == organizationId);

            if (organization == null)
            {
                return ApiResponse<OrganizationResponse>.FailResponse("Organization not found.");
            }

            var response = new OrganizationResponse
            {
                Id = organization.Id,
                Name = organization.Name,
                BusinessType = organization.BusinessType,
                Logo = organization.Logo,
                Address = organization.Address,
                City = organization.City,
                State = organization.State,
                Country = organization.Country,
                ZipCode = organization.ZipCode,
                PhoneNumber = organization.PhoneNumber,
                Email = organization.Email,
                Website = organization.Website,
                IsActive = organization.IsActive,
                AllowCustomerToChooseStaff = organization.AllowCustomerToChooseStaff
            };

            return ApiResponse<OrganizationResponse>.SuccessResponse(
                response,
                "Organization retrieved successfully.");
        }

        public async Task<ApiResponse<string>> UpdateOrganizationAsync(
            long organizationId,
            UpdateOrganizationRequest request)
        {
            var organization = await _context.Organizations
                .FirstOrDefaultAsync(x => x.Id == organizationId);

            if (organization == null)
            {
                return ApiResponse<string>.FailResponse("Organization not found.");
            }

            organization.Name = request.Name;
            organization.BusinessType = request.BusinessType;
            organization.Address = request.Address;
            organization.City = request.City;
            organization.State = request.State;
            organization.Country = request.Country;
            organization.ZipCode = request.ZipCode;
            organization.PhoneNumber = request.PhoneNumber;
            organization.Email = request.Email;
            organization.Website = request.Website;
            organization.UpdatedOn = DateTime.UtcNow;
            organization.AllowCustomerToChooseStaff = request.AllowCustomerToChooseStaff;

            await _context.SaveChangesAsync();

            return ApiResponse<string>.SuccessResponse(
                "Organization Updated",
                "Organization updated successfully.");
        }
    }
}