using AppointmentPlatform.API.Data;
using AppointmentPlatform.API.DTOs.Auth.Requests;
using AppointmentPlatform.API.DTOs.Auth.Responses;
using AppointmentPlatform.API.DTOs.Common;
using AppointmentPlatform.API.Entities;
using AppointmentPlatform.API.Helpers;
using AppointmentPlatform.API.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AppointmentPlatform.API.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly RoleManager<IdentityRole<long>> _roleManager;
        private readonly IJwtService _jwtService;
        private readonly IEmailService _emailService;
        private readonly ApplicationDbContext _context;

        public AuthService(
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager,
    RoleManager<IdentityRole<long>> roleManager,
    IJwtService jwtService,
    IEmailService emailService,
    ApplicationDbContext context)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
            _jwtService = jwtService;
            _emailService = emailService;
            _context = context;
        }

        #region Register Owner

        public async Task<ApiResponse<string>> RegisterOwnerAsync(RegisterOwnerRequest request)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // Check Existing Email
                var existingUser = await _userManager.FindByEmailAsync(request.Email);

                if (existingUser != null)
                {
                    return ApiResponse<string>.FailResponse("Email already exists.");
                }

                // Create Organization
                var organization = new Organization
                {
                    Name = request.OrganizationName,
                    BusinessType = request.BusinessType,
                    IsActive = true,
                    CreatedOn = DateTime.UtcNow
                };

                _context.Organizations.Add(organization);
                await _context.SaveChangesAsync();

                // Create Owner User
                var user = new ApplicationUser
                {
                    FirstName = request.FirstName,
                    LastName = request.LastName,
                    UserName = request.Email,
                    Email = request.Email,
                    PhoneNumber = request.PhoneNumber,
                    OrganizationId = organization.Id,
                    IsActive = true,
                    CreatedOn = DateTime.UtcNow
                };

                var result = await _userManager.CreateAsync(user, request.Password);

                if (!result.Succeeded)
                {
                    await transaction.RollbackAsync();

                    return ApiResponse<string>.FailResponse(
                        "Registration Failed",
                        result.Errors.Select(x => x.Description).ToList());
                }

                // Assign Owner Role
                await _userManager.AddToRoleAsync(user, Roles.Owner);

                await transaction.CommitAsync();

                return ApiResponse<string>.SuccessResponse(
                    "Owner Registered Successfully",
                    "Registration Successful");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();

                return ApiResponse<string>.FailResponse(ex.Message);
            }
        }

        #endregion

        #region Login

        public async Task<ApiResponse<LoginResponse>> LoginAsync(LoginRequest request)
        {
            // Find user by email
            var user = await _userManager.FindByEmailAsync(request.Email);

            if (user == null)
            {
                return ApiResponse<LoginResponse>.FailResponse("Invalid email or password.");
            }

            // Check if user is active
            if (!user.IsActive)
            {
                return ApiResponse<LoginResponse>.FailResponse("Your account is inactive.");
            }

            // Check password
            var passwordValid = await _userManager.CheckPasswordAsync(user, request.Password);

            if (!passwordValid)
            {
                return ApiResponse<LoginResponse>.FailResponse("Invalid email or password.");
            }

            // Check email confirmation
            //if (!await _userManager.IsEmailConfirmedAsync(user))
            //{
            //    return ApiResponse<LoginResponse>.FailResponse("Please verify your email before logging in.");
            //}

            // Get user roles
            var roles = await _userManager.GetRolesAsync(user);

            // Generate JWT
            var accessToken = _jwtService.GenerateAccessToken(user, roles);

            // Generate Refresh Token
            var refreshToken = _jwtService.GenerateRefreshToken();

            // Create Refresh Token Entity
            var refreshTokenEntity = new RefreshToken
            {
                Token = refreshToken,
                UserId = user.Id,
                ExpiryDate = DateTime.UtcNow.AddDays(7),
                IsRevoked = false
            };

            _context.RefreshTokens.Add(refreshTokenEntity);
            await _context.SaveChangesAsync();

            var response = new LoginResponse
            {
                UserId = user.Id,
                FullName = $"{user.FirstName} {user.LastName}",
                Email = user.Email!,
                OrganizationId = user.OrganizationId,
                Roles = roles.ToList(),
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                ExpiresAt = DateTime.UtcNow.AddMinutes(30)
            };

            return ApiResponse<LoginResponse>.SuccessResponse(
                response,
                "Login Successful");
        }

        #endregion

        #region Refresh Token

        public async Task<ApiResponse<LoginResponse>> RefreshTokenAsync(RefreshTokenRequest request)
        {
            var refreshToken = await _context.RefreshTokens
                .Include(x => x.User)
                .FirstOrDefaultAsync(x =>
                    x.Token == request.RefreshToken &&
                    !x.IsRevoked);

            if (refreshToken == null)
            {
                return ApiResponse<LoginResponse>.FailResponse("Invalid refresh token.");
            }

            if (refreshToken.ExpiryDate < DateTime.UtcNow)
            {
                return ApiResponse<LoginResponse>.FailResponse("Refresh token expired.");
            }

            var user = refreshToken.User;

            if (user == null)
            {
                return ApiResponse<LoginResponse>.FailResponse("User not found.");
            }

            var roles = await _userManager.GetRolesAsync(user);

            // Revoke old token
            refreshToken.IsRevoked = true;

            // Create new refresh token
            var newRefreshToken = _jwtService.GenerateRefreshToken();

            _context.RefreshTokens.Add(new RefreshToken
            {
                Token = newRefreshToken,
                UserId = user.Id,
                ExpiryDate = DateTime.UtcNow.AddDays(7),
                IsRevoked = false
            });

            await _context.SaveChangesAsync();

            var accessToken = _jwtService.GenerateAccessToken(user, roles);

            return ApiResponse<LoginResponse>.SuccessResponse(
                new LoginResponse
                {
                    UserId = user.Id,
                    FullName = $"{user.FirstName} {user.LastName}",
                    Email = user.Email!,
                    OrganizationId = user.OrganizationId,
                    Roles = roles.ToList(),
                    AccessToken = accessToken,
                    RefreshToken = newRefreshToken,
                    ExpiresAt = DateTime.UtcNow.AddMinutes(30)
                },
                "Token refreshed successfully");
        }

        #endregion

        #region Logout

        public async Task<ApiResponse<string>> LogoutAsync(string refreshToken)
        {
            var token = await _context.RefreshTokens
                .FirstOrDefaultAsync(x =>
                    x.Token == refreshToken &&
                    !x.IsRevoked);

            if (token == null)
            {
                return ApiResponse<string>.FailResponse("Invalid refresh token.");
            }

            token.IsRevoked = true;

            await _context.SaveChangesAsync();

            return ApiResponse<string>.SuccessResponse(
                "Logout Successful",
                "User logged out successfully.");
        }

        #endregion

        #region Forgot Password

        public async Task<ApiResponse<string>> ForgotPasswordAsync(ForgotPasswordRequest request)
        {
            var user = await _userManager.FindByEmailAsync(request.Email);

            // Don't reveal whether the email exists
            if (user == null)
            {
                return ApiResponse<string>.SuccessResponse(
                    "If the email exists, a password reset link has been sent.",
                    "Success");
            }

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);

            var encodedToken = Uri.EscapeDataString(token);

            // Temporary reset link (later this will point to your frontend)
            var resetLink =
                $"https://localhost:7039/reset-password?email={user.Email}&token={encodedToken}";

            // Send email only if SMTP is configured
            try
            {
                await _emailService.SendEmailAsync(
                    user.Email!,
                    "Reset Password",
                    $@"
            <h2>Appointment Platform</h2>
            <p>Click the link below to reset your password.</p>
            <a href='{resetLink}'>Reset Password</a>");
            }
            catch
            {
                // Ignore email errors during development
            }

            return ApiResponse<string>.SuccessResponse(
                resetLink,
                "Password reset link generated successfully.");
        }

        #endregion

        #region Reset Password

        public async Task<ApiResponse<string>> ResetPasswordAsync(ResetPasswordRequest request)
        {
            var user = await _userManager.FindByEmailAsync(request.Email);

            if (user == null)
            {
                return ApiResponse<string>.FailResponse("User not found.");
            }

            if (request.NewPassword != request.ConfirmPassword)
            {
                return ApiResponse<string>.FailResponse("Passwords do not match.");
            }

            var token = Uri.UnescapeDataString(request.Token);

            var result = await _userManager.ResetPasswordAsync(
                user,
                token,
                request.NewPassword);

            if (!result.Succeeded)
            {
                return ApiResponse<string>.FailResponse(
                    "Password reset failed.",
                    result.Errors.Select(x => x.Description).ToList());
            }

            return ApiResponse<string>.SuccessResponse(
                "Password Reset Successful",
                "Password has been reset successfully.");
        }

        #endregion

        #region Verify Email

        public Task<ApiResponse<string>> VerifyEmailAsync(string userId, string token)
        {
            throw new NotImplementedException();
        }

        #endregion
    }
}