using Microsoft.AspNetCore.Identity;

namespace AppointmentPlatform.API.Entities
{
    public class ApplicationUser : IdentityUser<long>
    {
        public long? OrganizationId { get; set; }

        public virtual Organization? Organization { get; set; }

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string? ProfileImage { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedOn { get; set; }
    }
}