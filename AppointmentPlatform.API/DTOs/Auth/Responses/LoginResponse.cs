namespace AppointmentPlatform.API.DTOs.Auth.Responses
{
    public class LoginResponse
    {
        public long UserId { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public long? OrganizationId { get; set; }

        public List<string> Roles { get; set; } = new();

        public string AccessToken { get; set; } = string.Empty;

        public string RefreshToken { get; set; } = string.Empty;

        public DateTime ExpiresAt { get; set; }
    }
}