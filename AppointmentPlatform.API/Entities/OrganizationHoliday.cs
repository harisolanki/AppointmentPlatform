namespace AppointmentPlatform.API.Entities
{
    public class OrganizationHoliday : BaseEntity
    {
        public long OrganizationId { get; set; }

        public DateOnly HolidayDate { get; set; }

        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        public virtual Organization Organization { get; set; } = null!;
    }
}