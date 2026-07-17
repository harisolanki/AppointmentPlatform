namespace AppointmentPlatform.API.Entities
{
    public class ServiceCategory : BaseEntity
    {
        public long OrganizationId { get; set; }

        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;

        // Navigation Properties
        public virtual Organization Organization { get; set; } = null!;

        public virtual ICollection<Service> Services { get; set; }
            = new List<Service>();
    }
}