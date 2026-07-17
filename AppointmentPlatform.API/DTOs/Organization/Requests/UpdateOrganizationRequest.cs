namespace AppointmentPlatform.API.DTOs.Organization.Requests
{
    public class UpdateOrganizationRequest
    {
        public string Name { get; set; } = string.Empty;

        public string BusinessType { get; set; } = string.Empty;

        public string? Address { get; set; }

        public string? City { get; set; }

        public string? State { get; set; }

        public string? Country { get; set; }

        public string? ZipCode { get; set; }

        public string? PhoneNumber { get; set; }

        public string? Email { get; set; }

        public string? Website { get; set; }

        public bool AllowCustomerToChooseStaff { get; set; } = true;
    }
}