namespace AppointmentPlatform.API.DTOs.ServiceCategory.Responses
{
    public class ServiceCategoryResponse
    {
        public long Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public bool IsActive { get; set; }
    }
}