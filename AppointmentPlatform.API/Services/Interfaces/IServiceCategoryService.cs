using AppointmentPlatform.API.DTOs.Common;
using AppointmentPlatform.API.DTOs.ServiceCategory.Requests;
using AppointmentPlatform.API.DTOs.ServiceCategory.Responses;

namespace AppointmentPlatform.API.Services.Interfaces
{
    public interface IServiceCategoryService
    {
        Task<ApiResponse<string>> CreateAsync(CreateServiceCategoryRequest request);

        Task<ApiResponse<List<ServiceCategoryResponse>>> GetAllAsync();

        Task<ApiResponse<ServiceCategoryResponse>> GetByIdAsync(long id);

        Task<ApiResponse<string>> UpdateAsync(long id, UpdateServiceCategoryRequest request);

        Task<ApiResponse<string>> DeleteAsync(long id);
    }
}
