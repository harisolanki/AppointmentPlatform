using AppointmentPlatform.API.DTOs.Common;
using AppointmentPlatform.API.DTOs.Organization.Requests;
using AppointmentPlatform.API.DTOs.Organization.Responses;

namespace AppointmentPlatform.API.Services.Interfaces
{
    public interface IOrganizationService
    {
        Task<ApiResponse<OrganizationResponse>> GetOrganizationAsync(long organizationId);

        Task<ApiResponse<string>> UpdateOrganizationAsync(
            long organizationId,
            UpdateOrganizationRequest request);
    }
}