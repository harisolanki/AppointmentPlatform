using AppointmentPlatform.API.DTOs;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AppointmentPlatform.API.Entities
{
    public class Organization : BaseEntity
    {
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(100)]
        public string BusinessType { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Logo { get; set; }

        [MaxLength(300)]
        public string? Address { get; set; }

        [MaxLength(100)]
        public string? City { get; set; }

        [MaxLength(100)]
        public string? State { get; set; }

        [MaxLength(100)]
        public string? Country { get; set; }

        [MaxLength(20)]
        public string? ZipCode { get; set; }

        [MaxLength(20)]
        public string? PhoneNumber { get; set; }

        [MaxLength(200)]
        public string? Email { get; set; }

        [MaxLength(300)]
        public string? Website { get; set; }

        public bool IsActive { get; set; } = true;

        public bool AllowCustomerToChooseStaff { get; set; } = true;

        // Navigation Properties
        public virtual ICollection<ApplicationUser> Users { get; set; }
            = new List<ApplicationUser>();

        public virtual ICollection<Service> Services { get; set; }
            = new List<Service>();

        public virtual ICollection<Appointment> Appointments { get; set; }
            = new List<Appointment>();

        public virtual ICollection<ServiceCategory> ServiceCategories { get; set; }
            = new List<ServiceCategory>();
        public virtual ICollection<BusinessHour> BusinessHours { get; set; }
            = new List<BusinessHour>();

        public virtual ICollection<OrganizationHoliday> Holidays { get; set; }
            = new List<OrganizationHoliday>();
    }
}