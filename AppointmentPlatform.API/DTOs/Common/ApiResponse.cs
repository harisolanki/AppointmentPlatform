using AppointmentPlatform.API.DTOs.ServiceCategory.Responses;

namespace AppointmentPlatform.API.DTOs.Common
{
    public class ApiResponse<T>
    {
        public bool Success { get; set; }

        public string Message { get; set; } = string.Empty;

        public T? Data { get; set; }

        public List<string>? Errors { get; set; }

        public static ApiResponse<T> SuccessResponse(T data, string message = "")
        {
            return new ApiResponse<T>
            {
                Success = true,
                Message = message,
                Data = data
            };
        }

        public static ApiResponse<T> FailResponse(string message, List<string>? errors = null)
        {
            return new ApiResponse<T>
            {
                Success = false,
                Message = message,
                Errors = errors
            };
        }

        internal static ApiResponse<List<ServiceCategoryResponse>> SuccessResponse(string v, List<ServiceCategoryResponse> categories)
        {
            throw new NotImplementedException();
        }

        internal static ApiResponse<ServiceCategoryResponse> SuccessResponse(string v, ServiceCategoryResponse category)
        {
            throw new NotImplementedException();
        }
    }
}