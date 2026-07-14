namespace AppointmentPlatform.API.DTOs.Staff.Responses
{
    public class StaffResponse
    {
        public long Id { get; set; }

        public long? OrganizationId { get; set; }

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public bool IsActive { get; set; }
    }
}