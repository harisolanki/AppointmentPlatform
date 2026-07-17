using AppointmentPlatform.API.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AppointmentPlatform.API.Data
{
    public class ApplicationDbContext
        : IdentityDbContext<ApplicationUser, IdentityRole<long>, long>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Application Tables
        public DbSet<RefreshToken> RefreshTokens { get; set; }
        public DbSet<Organization> Organizations { get; set; }

        public DbSet<Appointment> Appointments { get; set; }

        public DbSet<Service> Services { get; set; }
        public DbSet<ServiceCategory> ServiceCategories { get; set; }

        public DbSet<StaffAssignedService> StaffAssignedServices { get; set; }

        public DbSet<Payment> Payments { get; set; }

        public DbSet<BusinessHour> BusinessHours { get; set; }

        public DbSet<OrganizationHoliday> OrganizationHolidays { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // ApplicationUser -> Organization
            builder.Entity<ApplicationUser>()
                .HasOne(x => x.Organization)
                .WithMany(x => x.Users)
                .HasForeignKey(x => x.OrganizationId)
                .OnDelete(DeleteBehavior.Restrict);

            // Service -> Organization
            builder.Entity<Service>()
                .HasOne(x => x.Organization)
                .WithMany(x => x.Services)
                .HasForeignKey(x => x.OrganizationId)
                .OnDelete(DeleteBehavior.Cascade);

            // ServiceCategory -> Organization
            builder.Entity<ServiceCategory>()
                .HasOne(x => x.Organization)
                .WithMany(x => x.ServiceCategories)
                .HasForeignKey(x => x.OrganizationId)
                .OnDelete(DeleteBehavior.Cascade);

            // Service -> ServiceCategory
            builder.Entity<Service>()
                .HasOne(x => x.ServiceCategory)
                .WithMany(x => x.Services)
                .HasForeignKey(x => x.ServiceCategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            // StaffService -> Staff
            builder.Entity<StaffAssignedService>()
                .HasOne(x => x.Staff)
                .WithMany()
                .HasForeignKey(x => x.StaffId)
                .OnDelete(DeleteBehavior.Cascade);

            // StaffService -> Service
            builder.Entity<StaffAssignedService>()
                .HasOne(x => x.Service)
                .WithMany(x => x.StaffServices)
                .HasForeignKey(x => x.ServiceId)
                .OnDelete(DeleteBehavior.Cascade);

            //// Customer -> ApplicationUser
            //builder.Entity<Customer>()
            //    .HasOne(x => x.User)
            //    .WithOne(x => x.CustomerProfile)
            //    .HasForeignKey<Customer>(x => x.UserId)
            //    .OnDelete(DeleteBehavior.Cascade);


            // Appointment -> Customer
            builder.Entity<Appointment>()
                .HasOne(x => x.Customer)
                .WithMany(x => x.CustomerAppointments)
                .HasForeignKey(x => x.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);


            // Appointment -> Staff
            builder.Entity<Appointment>()
                .HasOne(x => x.Staff)
                .WithMany(x => x.StaffAppointments)
                .HasForeignKey(x => x.StaffId)
                .OnDelete(DeleteBehavior.Restrict);


            // Appointment -> Organization
            builder.Entity<Appointment>()
                .HasOne(x => x.Organization)
                .WithMany(x => x.Appointments)
                .HasForeignKey(x => x.OrganizationId)
                .OnDelete(DeleteBehavior.Restrict);

            // Appointment -> Service
            builder.Entity<Appointment>()
                .HasOne(x => x.Service)
                .WithMany(x => x.Appointments)
                .HasForeignKey(x => x.ServiceId)
                .OnDelete(DeleteBehavior.Restrict);

            // Payment -> Appointment
            builder.Entity<Payment>()
                .HasOne(x => x.Appointment)
                .WithOne(x => x.Payment)
                .HasForeignKey<Payment>(x => x.AppointmentId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<BusinessHour>()
                .HasOne(x => x.Organization)
                .WithMany(x => x.BusinessHours)
                .HasForeignKey(x => x.OrganizationId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<OrganizationHoliday>()
                .HasOne(x => x.Organization)
                .WithMany(x => x.Holidays)
                .HasForeignKey(x => x.OrganizationId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}