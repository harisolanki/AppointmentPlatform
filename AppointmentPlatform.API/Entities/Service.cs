using AppointmentPlatform.API.Services.Implementations;

namespace AppointmentPlatform.API.Entities
{
    public class Service : BaseEntity
    {
        public long OrganizationId { get; set; }

        public long ServiceCategoryId { get; set; }

        public string Name { get; set; } = string.Empty;

        public string? ImageUrl { get; set; }

        public string? Description { get; set; }

        public decimal Price { get; set; }

        public int DurationInMinutes { get; set; }

        public string? Color { get; set; }

        public bool IsActive { get; set; } = true;

        // Navigation Properties
        public virtual Organization Organization { get; set; } = null!;

        public virtual ServiceCategory ServiceCategory { get; set; } = null!;

        public virtual ICollection<Appointment> Appointments { get; set; }
            = new List<Appointment>();

        public virtual ICollection<StaffAssignedService> StaffServices { get; set; }
            = new List<StaffAssignedService>();
    }
}