using AppointmentPlatform.API.Enum;

namespace AppointmentPlatform.API.Entities
{
    public class Appointment : BaseEntity
    {
        public long OrganizationId { get; set; }

        public long CustomerId { get; set; }      // <-- Add this

        public long StaffId { get; set; }

        public long ServiceId { get; set; }

        public DateOnly AppointmentDate { get; set; }

        public TimeOnly StartTime { get; set; }

        public TimeOnly EndTime { get; set; }

        public decimal Price { get; set; }

        public AppointmentStatus Status { get; set; } = AppointmentStatus.Pending;

        public string? Notes { get; set; }

        // Navigation Properties
        public virtual Organization Organization { get; set; } = null!;

        public virtual ApplicationUser Customer { get; set; } = null!;   // <-- Add this

        public virtual ApplicationUser Staff { get; set; } = null!;

        public virtual Service Service { get; set; } = null!;

        public virtual Payment? Payment { get; set; }
    }
}