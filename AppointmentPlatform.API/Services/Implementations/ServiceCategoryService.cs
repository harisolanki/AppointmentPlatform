using AppointmentPlatform.API.Data;
using AppointmentPlatform.API.DTOs.Common;
using AppointmentPlatform.API.DTOs.ServiceCategory.Requests;
using AppointmentPlatform.API.DTOs.ServiceCategory.Responses;
using AppointmentPlatform.API.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using AppointmentPlatform.API.Entities;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace AppointmentPlatform.API.Services.Implementations
{
    public class ServiceCategoryService : IServiceCategoryService
    {
        private readonly ApplicationDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private long GetOrganizationId()
        {
            var organizationId = _httpContextAccessor.HttpContext?.User
                .FindFirst("OrganizationId")?.Value;

            if (string.IsNullOrEmpty(organizationId))
                throw new UnauthorizedAccessException("Organization not found.");

            return Convert.ToInt64(organizationId);
        }


        public ServiceCategoryService(
            ApplicationDbContext context,
            IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<ApiResponse<string>> CreateAsync(CreateServiceCategoryRequest request)
        {
            try
            {
                var organizationId = GetOrganizationId();

                var exists = await _context.ServiceCategories.AnyAsync(x =>
                    x.OrganizationId == organizationId &&
                    x.Name.ToLower() == request.Name.ToLower() &&
                    !x.IsDeleted);

                if (exists)
                {
                    return ApiResponse<string>.FailResponse("Category already exists.");
                }

                var category = new ServiceCategory
                {
                    OrganizationId = organizationId,
                    Name = request.Name.Trim(),
                    Description = request.Description,
                    IsActive = true
                };

                _context.ServiceCategories.Add(category);

                await _context.SaveChangesAsync();

                return ApiResponse<string>.SuccessResponse(
                    "Category Created Successfully",
                    "Success");
            }
            catch (Exception ex)
            {
                return ApiResponse<string>.FailResponse(ex.Message);
            }
        }

        public async Task<ApiResponse<string>> DeleteAsync(long id)
        {
            try
            {
                var organizationId = GetOrganizationId();

                var category = await _context.ServiceCategories
                    .FirstOrDefaultAsync(x =>
                        x.Id == id &&
                        x.OrganizationId == organizationId &&
                        !x.IsDeleted);

                if (category == null)
                {
                    return ApiResponse<string>.FailResponse("Category not found.");
                }

                category.IsDeleted = true;
                category.UpdatedOn = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                return ApiResponse<string>
                    .SuccessResponse("Category deleted successfully.", "Success");
            }
            catch (Exception ex)
            {
                return ApiResponse<string>
                    .FailResponse(ex.Message);
            }
        }
        public async Task<ApiResponse<List<ServiceCategoryResponse>>> GetAllAsync()
        {
            try
            {
                var organizationId = GetOrganizationId();

                var categories = await _context.ServiceCategories
                    .Where(x => x.OrganizationId == organizationId && !x.IsDeleted)
                    .Select(x => new ServiceCategoryResponse
                    {
                        Id = x.Id,
                        Name = x.Name,
                        Description = x.Description,
                        IsActive = x.IsActive
                    })
                    .ToListAsync();

                return ApiResponse<List<ServiceCategoryResponse>>
                    .SuccessResponse("Categories fetched successfully.", categories);
            }
            catch (Exception ex)
            {
                return ApiResponse<List<ServiceCategoryResponse>>
                    .FailResponse(ex.Message);
            }
        }

        public async Task<ApiResponse<ServiceCategoryResponse>> GetByIdAsync(long id)
        {
            try
            {
                var organizationId = GetOrganizationId();

                var category = await _context.ServiceCategories
                    .Where(x => x.Id == id &&
                                x.OrganizationId == organizationId &&
                                !x.IsDeleted)
                    .Select(x => new ServiceCategoryResponse
                    {
                        Id = x.Id,
                        Name = x.Name,
                        Description = x.Description,
                        IsActive = x.IsActive
                    })
                    .FirstOrDefaultAsync();

                if (category == null)
                {
                    return ApiResponse<ServiceCategoryResponse>
                        .FailResponse("Category not found.");
                }

                return ApiResponse<ServiceCategoryResponse>
                    .SuccessResponse("Category fetched successfully.", category);
            }
            catch (Exception ex)
            {
                return ApiResponse<ServiceCategoryResponse>
                    .FailResponse(ex.Message);
            }
        }

        public async Task<ApiResponse<string>> UpdateAsync(long id, UpdateServiceCategoryRequest request)
        {
            try
            {
                var organizationId = GetOrganizationId();

                var category = await _context.ServiceCategories
                    .FirstOrDefaultAsync(x =>
                        x.Id == id &&
                        x.OrganizationId == organizationId &&
                        !x.IsDeleted);

                if (category == null)
                {
                    return ApiResponse<string>.FailResponse("Category not found.");
                }

                category.Name = request.Name.Trim();
                category.Description = request.Description;
                category.IsActive = request.IsActive;
                category.UpdatedOn = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                return ApiResponse<string>
                    .SuccessResponse("Category updated successfully.", "Success");
            }
            catch (Exception ex)
            {
                return ApiResponse<string>
                    .FailResponse(ex.Message);
            }
        }
    }
}