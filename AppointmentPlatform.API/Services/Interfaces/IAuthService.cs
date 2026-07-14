using AppointmentPlatform.API.DTOs.Auth.Requests;
using AppointmentPlatform.API.DTOs.Auth.Responses;
using AppointmentPlatform.API.DTOs.Common;

namespace AppointmentPlatform.API.Services.Interfaces
{
    public interface IAuthService
    {
        Task<ApiResponse<string>> RegisterOwnerAsync(RegisterOwnerRequest request);

        Task<ApiResponse<LoginResponse>> LoginAsync(LoginRequest request);

        Task<ApiResponse<LoginResponse>> RefreshTokenAsync(RefreshTokenRequest request);

        Task<ApiResponse<string>> LogoutAsync(string refreshToken);

        Task<ApiResponse<string>> ForgotPasswordAsync(ForgotPasswordRequest request);

        Task<ApiResponse<string>> ResetPasswordAsync(ResetPasswordRequest request);

        Task<ApiResponse<string>> VerifyEmailAsync(string userId, string token);
    }
}