using AppointmentPlatform.API.Entities;

namespace AppointmentPlatform.API.Services.Interfaces
{
    public interface IJwtService
    {
        string GenerateAccessToken(ApplicationUser user, IList<string> roles);

        string GenerateRefreshToken();
    }
}