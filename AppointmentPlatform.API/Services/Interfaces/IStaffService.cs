using AppointmentPlatform.API.DTOs.Common;
using AppointmentPlatform.API.DTOs.Staff.Requests;
using AppointmentPlatform.API.DTOs.Staff.Responses;

namespace AppointmentPlatform.API.Services.Interfaces
{
    public interface IStaffService
    {
        Task<ApiResponse<string>> CreateStaffAsync(
            long organizationId,
            CreateStaffRequest request);

        Task<ApiResponse<List<StaffResponse>>> GetAllStaffAsync(
            long organizationId);

        Task<ApiResponse<StaffResponse>> GetStaffByIdAsync(
            long organizationId,
            long staffId);

        Task<ApiResponse<string>> UpdateStaffAsync(
            long organizationId,
            long staffId,
            UpdateStaffRequest request);

        Task<ApiResponse<string>> DeleteStaffAsync(
            long organizationId,
            long staffId);
    }
}