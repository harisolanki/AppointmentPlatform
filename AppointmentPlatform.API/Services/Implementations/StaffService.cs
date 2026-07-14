using AppointmentPlatform.API.DTOs.Common;
using AppointmentPlatform.API.DTOs.Staff.Requests;
using AppointmentPlatform.API.DTOs.Staff.Responses;
using AppointmentPlatform.API.Entities;
using AppointmentPlatform.API.Helpers;
using AppointmentPlatform.API.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AppointmentPlatform.API.Services.Implementations
{
    public class StaffService : IStaffService
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public StaffService(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<ApiResponse<string>> CreateStaffAsync(
            long organizationId,
            CreateStaffRequest request)
        {
            var existingUser = await _userManager.FindByEmailAsync(request.Email);

            if (existingUser != null)
            {
                return ApiResponse<string>.FailResponse("Email already exists.");
            }

            var staff = new ApplicationUser
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                UserName = request.Email,
                Email = request.Email,
                PhoneNumber = request.PhoneNumber,
                OrganizationId = organizationId,
                IsActive = true,
                EmailConfirmed = true,
                CreatedOn = DateTime.UtcNow
            };

            var result = await _userManager.CreateAsync(staff, request.Password);

            if (!result.Succeeded)
            {
                return ApiResponse<string>.FailResponse(
                    "Unable to create staff.",
                    result.Errors.Select(x => x.Description).ToList());
            }

            await _userManager.AddToRoleAsync(staff, Roles.Staff);

            return ApiResponse<string>.SuccessResponse(
                "Staff Created Successfully",
                "Staff created successfully.");
        }

       public async Task<ApiResponse<List<StaffResponse>>> GetAllStaffAsync(long organizationId)
{
    var users = await _userManager.Users
        .Where(x => x.OrganizationId == organizationId && x.IsActive)
        .ToListAsync();

    var response = new List<StaffResponse>();

    foreach (var user in users)
    {
        var roles = await _userManager.GetRolesAsync(user);

        if (!roles.Contains(Roles.Staff))
            continue;

        response.Add(new StaffResponse
        {
            Id = user.Id,
            OrganizationId = user.OrganizationId,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email!,
            PhoneNumber = user.PhoneNumber!,
            IsActive = user.IsActive
        });
    }

    return ApiResponse<List<StaffResponse>>.SuccessResponse(
        response,
        "Staff list retrieved successfully.");
}

        public async Task<ApiResponse<StaffResponse>> GetStaffByIdAsync(
            long organizationId,
            long staffId)
        {
            var staff = await _userManager.Users.FirstOrDefaultAsync(x =>
                x.Id == staffId &&
                x.OrganizationId == organizationId);

            if (staff == null)
            {
                return ApiResponse<StaffResponse>.FailResponse("Staff not found.");
            }

            var response = new StaffResponse
            {
                Id = staff.Id,
                OrganizationId = staff.OrganizationId,
                FirstName = staff.FirstName,
                LastName = staff.LastName,
                Email = staff.Email!,
                PhoneNumber = staff.PhoneNumber!,
                IsActive = staff.IsActive
            };

            return ApiResponse<StaffResponse>.SuccessResponse(
                response,
                "Staff retrieved successfully.");
        }

        public async Task<ApiResponse<string>> UpdateStaffAsync(
            long organizationId,
            long staffId,
            UpdateStaffRequest request)
        {
            var staff = await _userManager.Users.FirstOrDefaultAsync(x =>
                x.Id == staffId &&
                x.OrganizationId == organizationId);

            if (staff == null)
            {
                return ApiResponse<string>.FailResponse("Staff not found.");
            }

            staff.FirstName = request.FirstName;
            staff.LastName = request.LastName;
            staff.PhoneNumber = request.PhoneNumber;
            staff.IsActive = request.IsActive;
            staff.UpdatedOn = DateTime.UtcNow;

            var result = await _userManager.UpdateAsync(staff);

            if (!result.Succeeded)
            {
                return ApiResponse<string>.FailResponse(
                    "Unable to update staff.",
                    result.Errors.Select(x => x.Description).ToList());
            }

            return ApiResponse<string>.SuccessResponse(
                "Staff Updated Successfully",
                "Staff updated successfully.");
        }

        public async Task<ApiResponse<string>> DeleteStaffAsync(
            long organizationId,
            long staffId)
        {
            var staff = await _userManager.Users.FirstOrDefaultAsync(x =>
                x.Id == staffId &&
                x.OrganizationId == organizationId);

            if (staff == null)
            {
                return ApiResponse<string>.FailResponse("Staff not found.");
            }

            staff.IsActive = false;
            staff.UpdatedOn = DateTime.UtcNow;

            await _userManager.UpdateAsync(staff);

            return ApiResponse<string>.SuccessResponse(
                "Staff Deactivated Successfully",
                "Staff deleted successfully.");
        }
    }
}