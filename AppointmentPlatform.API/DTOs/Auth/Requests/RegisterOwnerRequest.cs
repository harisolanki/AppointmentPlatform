namespace AppointmentPlatform.API.DTOs.Auth.Requests
{
    public class RegisterOwnerRequest
    {
        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;

        public string ConfirmPassword { get; set; } = string.Empty;

        public string OrganizationName { get; set; } = string.Empty;

        public string BusinessType { get; set; } = string.Empty;
    }
}