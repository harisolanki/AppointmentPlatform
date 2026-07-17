namespace AppointmentPlatform.API.Entities
{
    public class StaffAssignedService : BaseEntity
    {
        public long StaffId { get; set; }

        public long ServiceId { get; set; }

        // Navigation Properties
        public virtual ApplicationUser Staff { get; set; } = null!;

        public virtual Service Service { get; set; } = null!;
    }
}