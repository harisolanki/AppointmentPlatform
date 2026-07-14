namespace AppointmentPlatform.API.DTOs.Staff.Requests
{
    public class UpdateStaffRequest
    {
        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public bool IsActive { get; set; }
    }
}