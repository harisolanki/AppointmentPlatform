namespace AppointmentPlatform.API.Entities
{
    public class BusinessHour : BaseEntity
    {
        public long OrganizationId { get; set; }

        public DayOfWeek DayOfWeek { get; set; }

        public TimeOnly OpeningTime { get; set; }

        public TimeOnly ClosingTime { get; set; }

        public bool IsClosed { get; set; }

        public virtual Organization Organization { get; set; } = null!;
    }
}